using System;
using System.Collections.Generic;
using RodentDefense.Core;

namespace RodentDefense.GameLogic
{
    [Serializable]
    public class StatusEffect
    {
        public StatusType Type;
        public float Duration;
        public float Magnitude;
        public float TickInterval;
        public float TickTimer;
    }

    [Serializable]
    public class BenchItem
    {
        public string Id;
        public string TowerKind;
        public int Tier;
    }

    [Serializable]
    public class PlacedTower
    {
        public string Id;
        public string TowerKind;
        public int Tier;
        public int SlotIndex;
        public float Cooldown;
        public int Kills;
        public TargetMode TargetMode;
        public int[] UpgradeLevels = { 0, 0, 0 }; // [path0, path1, path2]
        public float X;
        public float Y;
    }

    [Serializable]
    public class EnemyState
    {
        public string Id;
        public string EnemyType;
        public float Dist; // distance along path
        public float Hp;
        public float MaxHp;
        public float BaseSpeed;
        public float Armor;
        public float MagicResist;
        public float Shield;
        public float ShieldMax;
        public bool IsBoss;
        public bool IsFlying;
        public int PathIndex;
        public List<StatusEffect> StatusEffects = new();
    }

    [Serializable]
    public class ProjectileState
    {
        public string Id;
        public float X;
        public float Y;
        public string TargetId;
        public string TowerKind;
        public float Damage;
        public DamageType DamageType;
        public float SplashRadius;
        public float Speed;
        public ProjectileBehavior Behavior;
        public int PierceCount;
        public int ChainCount;
        public List<string> ChainHitIds = new();
        public List<StatusEffect> OnHitEffects = new();
    }

    [Serializable]
    public class WaveRuntime
    {
        public int Spawned;
        public int Total;
        public float SpawnTimer;
        public float SpawnInterval;
        public List<WaveSpawnEntry> SpawnQueue = new();
        public int QueueIndex;
        public int QueueSpawned;
        public bool IsBossWave;
    }

    [Serializable]
    public class WaveSpawnEntry
    {
        public string EnemyType;
        public int Count;
        public float Hp;
        public float Speed;
        public float Armor;
        public float MagicResist;
        public float Shield;
        public bool IsBoss;
        public bool IsFlying;
        public float SpawnDelay;
    }

    [Serializable]
    public class AbilityState
    {
        public string AbilityId;
        public float CooldownRemaining;
        public int UsesThisRun;
    }

    [Serializable]
    public class ActiveAbilityEffect
    {
        public string Type;
        public float ActivatedAt;
        public float Duration;
    }

    [Serializable]
    public class AggregatedModifiers
    {
        public float TowerDamageMul = 1f;
        public float TowerFireRateMul = 1f;
        public float TowerRangeMul = 1f;
        public float TowerSpeedMul = 1f;
        public float EnemyHpMul = 1f;
        public float EnemySpeedMul = 1f;
        public float CritChance;
        public float CritDamageMul = 2f;
        public float GoldPerKillBonus;
        public float GoldInterest;
        public float EntropyPerKill;
        public float LeakDamageReduction;
        public float SummonRareBonus;
        public float ShopDiscount;
        public int ExtraSlots;
        public int ExtraBench;
    }

    /// <summary>
    /// Complete serializable game state. Direct port of TypeScript SerializedGameState.
    /// </summary>
    [Serializable]
    public class SerializedGameState
    {
        public int SchemaVersion = Constants.GAME_SCHEMA_VERSION;
        public int RunSeed;
        public uint RngState;
        public GamePhase Phase;
        public int WaveIndex;
        public string MapId = "meadow";
        public bool AutoWave = true;
        public int GameSpeed = 1;
        public bool Paused;
        public float ElapsedTime;
        public float Gold;
        public float EntropyShards;
        public int BaseHp;
        public int TotalLeaks;
        public int TotalKills;
        public DifficultyMode Difficulty;
        public float NextSummonRareBonus;
        public int NextId;

        public List<BenchItem> Bench = new();
        public List<PlacedTower> Slots = new();
        public List<EnemyState> Enemies = new();
        public List<ProjectileState> Projectiles = new();
        public List<string> ActiveModifierIds = new();
        public string[] ModifierChoices;
        public WaveRuntime Wave;
        public List<AbilityState> AbilityStates = new();
        public List<ActiveAbilityEffect> ActiveEffects = new();
    }

    /// <summary>
    /// Full game state with derived multipliers applied.
    /// </summary>
    public class GameStateWithDerived
    {
        public SerializedGameState Raw;
        public AggregatedModifiers Modifiers;
        public int SlotCount;
        public int BenchMax;
        public float GoldMul;
        public float XpMul;
    }
}
