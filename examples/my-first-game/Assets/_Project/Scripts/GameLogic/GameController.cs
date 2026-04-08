using System.Collections.Generic;
using UnityEngine;
using RodentDefense.Core;
using RodentDefense.Data;

namespace RodentDefense.GameLogic
{
    /// <summary>
    /// Main game controller. Pure C# (no MonoBehaviour).
    /// Manages all game actions and the tick loop.
    /// Direct port of GameController.ts.
    /// </summary>
    public class GameController
    {
        private SerializedGameState _state;
        private GameStateWithDerived _derived;
        private readonly GameDatabase _db;
        private RngService _rng;
        private bool _derivedDirty = true;

        public GameController(SerializedGameState initial, GameDatabase db)
        {
            _state = initial;
            _db = db;
            _rng = new RngService(initial.RunSeed);
            _rng.SetState(initial.RngState);
        }

        // --- State Access ---

        public SerializedGameState GetSerialized()
        {
            _state.RngState = _rng.GetState();
            return _state;
        }

        public GameStateWithDerived GetState()
        {
            if (_derivedDirty)
            {
                _derived = ModifierAggregator.AttachDerived(_state, _db);
                _derivedDirty = false;
            }
            return _derived;
        }

        // --- Factory ---

        public static SerializedGameState CreateNewRun(
            int seed, DifficultyMode difficulty, string mapId, GameDatabase db, RngService rng)
        {
            var state = new SerializedGameState
            {
                SchemaVersion = Constants.GAME_SCHEMA_VERSION,
                RunSeed = seed,
                RngState = (uint)seed,
                Phase = GamePhase.ModifierChoice,
                WaveIndex = 0,
                MapId = mapId,
                Difficulty = difficulty,
                Gold = Constants.INITIAL_GOLD,
                EntropyShards = Constants.INITIAL_ENTROPY,
                BaseHp = Constants.BASE_HP_START,
                AutoWave = true,
                GameSpeed = 1,
                NextId = 1,
                AbilityStates = AbilitySystem.CreateAbilityStates()
            };

            // Generate 3 initial modifier choices
            state.ModifierChoices = GenerateModifierChoices(db, state.ActiveModifierIds, rng);

            return state;
        }

        // --- Economy ---

        public int SummonCost()
        {
            return Mathf.Min(200, 28 + _state.WaveIndex * 3);
        }

        public int GetTowerCost(string towerKind)
        {
            var def = _db.GetTower(towerKind);
            return def?.GetBaseCost() ?? 100;
        }

        // --- Tower Actions ---

        public bool PurchaseTower(string towerKind)
        {
            if (_state.Phase != GamePhase.Prep && _state.Phase != GamePhase.Fighting)
                return false;

            var derived = GetState();
            if (_state.Bench.Count >= derived.BenchMax)
                return false;

            int cost = GetTowerCost(towerKind);
            if (_state.Gold < cost) return false;

            _state.Gold -= cost;
            _state.Bench.Add(new BenchItem
            {
                Id = $"t{_state.NextId++}",
                TowerKind = towerKind,
                Tier = 1
            });

            GameEvents.FireGoldChanged(_state.Gold);
            GameEvents.FirePlaySfx("summon");
            return true;
        }

        public bool Summon()
        {
            var derived = GetState();
            if (_state.Bench.Count >= derived.BenchMax) return false;

            int cost = SummonCost();
            if (_state.Gold < cost) return false;

            _state.Gold -= cost;

            // Pick tier (weighted)
            int[] tierWeights = (int[])Constants.TIER_WEIGHTS.Clone();
            float rareBonus = derived.Modifiers.SummonRareBonus;
            if (rareBonus > 0)
            {
                for (int i = 1; i < tierWeights.Length; i++)
                    tierWeights[i] += Mathf.RoundToInt(rareBonus * 20);
            }

            var tiers = new List<int> { 1, 2, 3, 4, 5 };
            int tier = _rng.PickWeighted(tiers, tierWeights);

            // Pick element (weighted)
            var elements = new List<TowerElement>
            {
                TowerElement.Physical, TowerElement.Energy,
                TowerElement.Cryo, TowerElement.Bio, TowerElement.Temporal
            };
            var element = _rng.PickWeighted(elements, Constants.ELEMENT_WEIGHTS);

            // Pick random tower of that element
            var towersOfElement = _db.GetTowersByElement(element);
            if (towersOfElement.Length == 0) return false;
            var towerDef = towersOfElement[_rng.Int(0, towersOfElement.Length)];

            _state.Bench.Add(new BenchItem
            {
                Id = $"t{_state.NextId++}",
                TowerKind = towerDef.TowerId,
                Tier = tier
            });

            // Decay rare bonus
            _state.NextSummonRareBonus = Mathf.Max(0, _state.NextSummonRareBonus - Constants.SUMMON_RARE_DECAY);
            _derivedDirty = true;

            GameEvents.FireGoldChanged(_state.Gold);
            GameEvents.FirePlaySfx("summon");
            return true;
        }

        public bool BuyEntropyBias()
        {
            if (_state.EntropyShards < Constants.ENTROPY_BIAS_COST) return false;
            _state.EntropyShards -= Constants.ENTROPY_BIAS_COST;
            _state.NextSummonRareBonus += Constants.ENTROPY_BIAS_BONUS;
            _derivedDirty = true;
            GameEvents.FireEntropyChanged(_state.EntropyShards);
            return true;
        }

        // --- Placement ---

        public bool IsValidPlacement(float x, float y)
        {
            var mapDef = _db.GetMap(_state.MapId);
            if (mapDef == null) return false;

            var paths = new Vector2[mapDef.Paths.Length][];
            for (int i = 0; i < mapDef.Paths.Length; i++)
                paths[i] = mapDef.Paths[i].Waypoints;

            return PlacementValidator.IsValidPlacement(x, y, paths, _state.Slots);
        }

        public bool PlaceTowerAt(string benchId, float x, float y)
        {
            if (_state.Phase != GamePhase.Prep && _state.Phase != GamePhase.Fighting)
                return false;
            if (!IsValidPlacement(x, y)) return false;

            BenchItem item = null;
            int benchIdx = -1;
            for (int i = 0; i < _state.Bench.Count; i++)
            {
                if (_state.Bench[i].Id == benchId)
                {
                    item = _state.Bench[i];
                    benchIdx = i;
                    break;
                }
            }
            if (item == null) return false;

            var tower = new PlacedTower
            {
                Id = item.Id,
                TowerKind = item.TowerKind,
                Tier = item.Tier,
                SlotIndex = _state.Slots.Count,
                Cooldown = 0,
                Kills = 0,
                TargetMode = TargetMode.Nearest,
                UpgradeLevels = new[] { 0, 0, 0 },
                X = x,
                Y = y
            };

            _state.Bench.RemoveAt(benchIdx);
            _state.Slots.Add(tower);

            GameEvents.FireTowerPlaced(tower.Id, tower.SlotIndex, new Vector2(x, y));
            GameEvents.FirePlaySfx("place");
            return true;
        }

        // --- Upgrades (BTD6 Cross-Path) ---

        public bool UpgradeTower(int slotIndex, int pathIndex)
        {
            if (slotIndex < 0 || slotIndex >= _state.Slots.Count) return false;
            var tower = _state.Slots[slotIndex];
            if (tower == null) return false;

            var towerDef = _db.GetTower(tower.TowerKind);
            if (towerDef?.UpgradePaths == null) return false;
            if (pathIndex < 0 || pathIndex >= 3) return false;

            int currentLevel = tower.UpgradeLevels[pathIndex];
            if (currentLevel >= 5) return false;

            // BTD6 cross-path rules
            // Only ONE path can go above level 2 (primary)
            // Only ONE other path can go to level 2 (cross-path)
            // Third path must stay at 0
            if (currentLevel >= 2)
            {
                // Check if another path is already above 2
                for (int p = 0; p < 3; p++)
                {
                    if (p != pathIndex && tower.UpgradeLevels[p] > 2)
                        return false; // can't have two paths above 2
                }
            }

            if (currentLevel >= 0 && currentLevel < 2)
            {
                // This will be level 1 or 2
                // Count how many paths are already > 0
                int pathsUsed = 0;
                int primaryPath = -1;
                for (int p = 0; p < 3; p++)
                {
                    if (tower.UpgradeLevels[p] > 0) pathsUsed++;
                    if (tower.UpgradeLevels[p] > 2) primaryPath = p;
                }

                // If we have a primary (>2), only one cross-path allowed
                if (primaryPath >= 0 && pathIndex != primaryPath && pathsUsed >= 2)
                {
                    // Check if this path is already the cross-path
                    if (tower.UpgradeLevels[pathIndex] == 0)
                    {
                        // This would be a third path — not allowed
                        for (int p = 0; p < 3; p++)
                        {
                            if (p != primaryPath && p != pathIndex && tower.UpgradeLevels[p] > 0)
                                return false;
                        }
                    }
                }
            }

            // Check cost
            var path = towerDef.UpgradePaths.Paths[pathIndex];
            if (currentLevel >= path.Levels.Length) return false;
            int cost = path.Levels[currentLevel].Cost;
            if (_state.Gold < cost) return false;

            _state.Gold -= cost;
            tower.UpgradeLevels[pathIndex] = currentLevel + 1;

            GameEvents.FireGoldChanged(_state.Gold);
            GameEvents.FireTowerUpgraded(tower.Id, pathIndex, currentLevel + 1);
            return true;
        }

        // --- Sell ---

        public bool SellTower(int slotIndex)
        {
            if (_state.Phase != GamePhase.Prep) return false;
            if (slotIndex < 0 || slotIndex >= _state.Slots.Count) return false;
            var tower = _state.Slots[slotIndex];
            if (tower == null) return false;

            var def = _db.GetTower(tower.TowerKind);
            int baseCost = def?.GetBaseCost() ?? 100;
            float refund = baseCost * tower.Tier * Constants.SELL_REFUND_RATE;
            _state.Gold += refund;

            GameEvents.FireTowerRemoved(tower.Id);
            GameEvents.FireGoldChanged(_state.Gold);
            GameEvents.FirePlaySfx("sell");
            _state.Slots.RemoveAt(slotIndex);
            return true;
        }

        public bool SellBenchItem(string benchId)
        {
            for (int i = 0; i < _state.Bench.Count; i++)
            {
                if (_state.Bench[i].Id == benchId)
                {
                    var item = _state.Bench[i];
                    _state.EntropyShards += Constants.ENTROPY_SELL_BASE + item.Tier * Constants.ENTROPY_SELL_PER_TIER;
                    _state.Bench.RemoveAt(i);
                    GameEvents.FireEntropyChanged(_state.EntropyShards);
                    GameEvents.FirePlaySfx("sell");
                    return true;
                }
            }
            return false;
        }

        // --- Target Mode ---

        public TargetMode? CycleTargetMode(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= _state.Slots.Count) return null;
            var tower = _state.Slots[slotIndex];
            if (tower == null) return null;
            tower.TargetMode = TargetingSystem.CycleMode(tower.TargetMode);
            return tower.TargetMode;
        }

        // --- Merge ---

        public bool MergeTriple(string towerKind, int tier)
        {
            bool success = MergeSystem.TryMerge(_state.Bench, towerKind, tier, ref _state.NextId);
            if (success)
            {
                GameEvents.FirePlaySfx("merge");
            }
            return success;
        }

        // --- Modifiers ---

        public bool PickModifier(string modifierId)
        {
            if (_state.Phase != GamePhase.ModifierChoice) return false;
            if (_state.ModifierChoices == null) return false;

            bool valid = false;
            foreach (var choice in _state.ModifierChoices)
            {
                if (choice == modifierId) { valid = true; break; }
            }
            if (!valid) return false;

            _state.ActiveModifierIds.Add(modifierId);
            _state.ModifierChoices = null;
            _state.Phase = GamePhase.Prep;
            _derivedDirty = true;

            GameEvents.FireModifierPicked(modifierId);
            GameEvents.FirePhaseChanged(GamePhase.Prep);
            GameEvents.FirePlaySfx("modifier_pick");
            return true;
        }

        // --- Wave ---

        public bool StartWave()
        {
            if (_state.Phase != GamePhase.Prep) return false;

            var mapDef = _db.GetMap(_state.MapId);
            if (mapDef == null) return false;

            var derived = GetState();
            var diff = _db.GetDifficulty(_state.Difficulty);

            // Build wave spawn queue
            if (_state.WaveIndex < _db.AllWaves.Length)
            {
                var template = _db.AllWaves[_state.WaveIndex];
                _state.Wave = WaveSpawner.BuildWaveSpawnQueue(
                    _state.WaveIndex, template, _db,
                    derived.Modifiers.EnemyHpMul, derived.Modifiers.EnemySpeedMul,
                    diff?.BossExtraAbilities ?? false);
            }
            else
            {
                _state.Wave = WaveSpawner.BuildInfiniteWave(
                    _state.WaveIndex, _db, _rng,
                    derived.Modifiers.EnemyHpMul, derived.Modifiers.EnemySpeedMul);
            }

            _state.Phase = GamePhase.Fighting;
            GameEvents.FireWaveStarted(_state.WaveIndex);
            GameEvents.FirePhaseChanged(GamePhase.Fighting);
            GameEvents.FirePlaySfx("wave_start");
            return true;
        }

        // --- Main Tick ---

        public void Tick(float dt)
        {
            if (_state.Paused) return;

            float scaledDt = dt * _state.GameSpeed;
            _state.ElapsedTime += scaledDt;

            if (_state.Phase == GamePhase.Fighting)
            {
                TickFighting(scaledDt);
            }

            AbilitySystem.TickCooldowns(_state.AbilityStates, scaledDt);
        }

        private void TickFighting(float dt)
        {
            // Spawn enemies from wave queue
            if (_state.Wave != null)
            {
                SpawnFromQueue(dt);
            }

            // Run combat
            var mapDef = _db.GetMap(_state.MapId);
            if (mapDef == null) return;

            var paths = new Vector2[mapDef.Paths.Length][];
            for (int i = 0; i < mapDef.Paths.Length; i++)
                paths[i] = mapDef.Paths[i].Waypoints;

            var derived = GetState();
            var result = CombatSystem.TickFighting(
                _state, _db, derived.Modifiers, paths, dt, _state.ElapsedTime);

            _state.Gold += result.GoldEarned * derived.GoldMul;

            // Spawn split children
            foreach (var split in result.SplitSpawns)
            {
                for (int i = 0; i < split.Count; i++)
                {
                    SpawnEnemyDirect(split.EnemyType, split.Dist - i * 5f, split.Hp, split.Speed, split.PathIndex);
                }
            }

            // Spawn summon minions
            foreach (var summon in result.SummonSpawns)
            {
                SpawnEnemyDirect("red_balloon", summon.Dist, summon.Hp, summon.Speed, summon.PathIndex);
            }

            // Check game over
            if (_state.BaseHp <= 0)
            {
                _state.Phase = GamePhase.Ended;
                GameEvents.FireGameOver();
                GameEvents.FirePhaseChanged(GamePhase.Ended);
                return;
            }

            // Check wave complete
            if (_state.Wave != null && _state.Wave.Spawned >= _state.Wave.Total && _state.Enemies.Count == 0)
            {
                OnWaveComplete();
            }

            GameEvents.FireGoldChanged(_state.Gold);
            GameEvents.FireBaseHpChanged(_state.BaseHp);
        }

        private void SpawnFromQueue(float dt)
        {
            var wave = _state.Wave;
            if (wave.QueueIndex >= wave.SpawnQueue.Count) return;

            wave.SpawnTimer -= dt;
            if (wave.SpawnTimer > 0) return;

            var entry = wave.SpawnQueue[wave.QueueIndex];

            // Handle delay before this group
            if (wave.QueueSpawned == 0 && entry.SpawnDelay > 0)
            {
                wave.SpawnTimer = entry.SpawnDelay;
                entry.SpawnDelay = 0; // only delay once
                return;
            }

            SpawnEnemy(entry);
            wave.QueueSpawned++;
            wave.Spawned++;
            wave.SpawnTimer = wave.SpawnInterval;

            if (wave.QueueSpawned >= entry.Count)
            {
                wave.QueueIndex++;
                wave.QueueSpawned = 0;
            }
        }

        private void SpawnEnemy(WaveSpawnEntry entry)
        {
            var enemy = new EnemyState
            {
                Id = $"e{_state.NextId++}",
                EnemyType = entry.EnemyType,
                Dist = 0,
                Hp = entry.Hp,
                MaxHp = entry.Hp,
                BaseSpeed = entry.Speed,
                Armor = entry.Armor,
                MagicResist = entry.MagicResist,
                Shield = entry.Shield,
                ShieldMax = entry.Shield,
                IsBoss = entry.IsBoss,
                IsFlying = entry.IsFlying,
                PathIndex = _rng.Int(0, Mathf.Max(1, GetMapPathCount())),
                StatusEffects = new List<StatusEffect>()
            };

            _state.Enemies.Add(enemy);
            GameEvents.FireEnemySpawned(enemy.Id, enemy.EnemyType, Vector2.zero);
        }

        private void SpawnEnemyDirect(string type, float dist, float hp, float speed, int pathIndex)
        {
            var enemy = new EnemyState
            {
                Id = $"e{_state.NextId++}",
                EnemyType = type,
                Dist = Mathf.Max(0, dist),
                Hp = hp,
                MaxHp = hp,
                BaseSpeed = speed,
                Armor = 0,
                MagicResist = 0,
                Shield = 0,
                ShieldMax = 0,
                IsBoss = false,
                IsFlying = false,
                PathIndex = pathIndex,
                StatusEffects = new List<StatusEffect>()
            };

            _state.Enemies.Add(enemy);
        }

        private void OnWaveComplete()
        {
            // Bonus gold
            int bonusGold = 20 + _state.WaveIndex * 2;
            if (_state.WaveIndex < _db.AllWaves.Length)
                bonusGold += _db.AllWaves[_state.WaveIndex].BonusGold;
            _state.Gold += bonusGold * GetState().GoldMul;

            // Gold interest
            var mods = GetState().Modifiers;
            if (mods.GoldInterest > 0)
            {
                _state.Gold += _state.Gold * mods.GoldInterest;
            }

            _state.WaveIndex++;
            _state.Wave = null;

            GameEvents.FireWaveCompleted(_state.WaveIndex - 1);

            // Modifier choice every 5 waves
            if (_state.WaveIndex % 5 == 0)
            {
                _state.ModifierChoices = GenerateModifierChoices(_db, _state.ActiveModifierIds, _rng);
                _state.Phase = GamePhase.ModifierChoice;
                GameEvents.FireModifierChoicesPresented(_state.ModifierChoices);
            }
            else if (_state.AutoWave)
            {
                _state.Phase = GamePhase.Prep;
                // Auto-start next wave after brief prep
            }
            else
            {
                _state.Phase = GamePhase.Prep;
            }

            GameEvents.FirePhaseChanged(_state.Phase);
            GameEvents.FireGoldChanged(_state.Gold);
        }

        // --- Abilities ---

        public bool ActivateAbility(string abilityId, float targetX = 0, float targetY = 0)
        {
            return AbilitySystem.TryActivate(abilityId, targetX, targetY, _state, _db, _state.ElapsedTime);
        }

        // --- Pause & Speed ---

        public bool TogglePause()
        {
            _state.Paused = !_state.Paused;
            return _state.Paused;
        }

        public void SetGameSpeed(int speed)
        {
            _state.GameSpeed = Mathf.Clamp(speed, 1, 2);
        }

        public int ToggleGameSpeed()
        {
            _state.GameSpeed = _state.GameSpeed == 1 ? 2 : 1;
            return _state.GameSpeed;
        }

        // --- Load ---

        public void Load(SerializedGameState data)
        {
            _state = data;
            _rng = new RngService(data.RunSeed);
            _rng.SetState(data.RngState);
            _derivedDirty = true;
        }

        // --- Helpers ---

        private int GetMapPathCount()
        {
            var mapDef = _db.GetMap(_state.MapId);
            return mapDef?.Paths?.Length ?? 1;
        }

        private static string[] GenerateModifierChoices(GameDatabase db, List<string> used, RngService rng)
        {
            var available = new List<string>();
            foreach (var mod in db.AllModifiers)
            {
                if (!used.Contains(mod.ModifierId))
                    available.Add(mod.ModifierId);
            }

            rng.Shuffle(available);
            int count = Mathf.Min(3, available.Count);
            var choices = new string[count];
            for (int i = 0; i < count; i++)
                choices[i] = available[i];
            return choices;
        }
    }
}
