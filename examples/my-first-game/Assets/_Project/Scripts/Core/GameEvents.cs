using System;
using UnityEngine;

namespace RodentDefense.Core
{
    /// <summary>
    /// Static event bus for decoupling game logic from presentation.
    /// All events are C# events (not UnityEvents) for performance.
    /// </summary>
    public static class GameEvents
    {
        // Phase & Wave
        public static event Action<GamePhase> OnPhaseChanged;
        public static event Action<int> OnWaveStarted;
        public static event Action<int> OnWaveCompleted;

        // Economy
        public static event Action<float> OnGoldChanged;
        public static event Action<int> OnBaseHpChanged;
        public static event Action<float> OnEntropyChanged;

        // Towers
        public static event Action<string, int, Vector2> OnTowerPlaced; // id, slotIndex, position
        public static event Action<string> OnTowerRemoved; // id
        public static event Action<string, int, int> OnTowerUpgraded; // id, pathIndex, newLevel
        public static event Action<string, string, int> OnMergeComplete; // towerKind, resultId, newTier
        public static event Action<string> OnTowerSelected; // id (null to deselect)

        // Enemies
        public static event Action<string, string, Vector2> OnEnemySpawned; // id, typeId, position
        public static event Action<string, Vector2> OnEnemyKilled; // id, position
        public static event Action<string> OnEnemyLeaked; // id
        public static event Action<string, Vector2, float, DamageType> OnEnemyDamaged; // id, pos, amount, type

        // Projectiles
        public static event Action<string, Vector2, Vector2, string> OnProjectileFired; // id, from, to, towerKind
        public static event Action<string, Vector2> OnProjectileHit; // id, position

        // Abilities
        public static event Action<string> OnAbilityActivated; // abilityId
        public static event Action<string, Vector2> OnAbilityTargeted; // abilityId, position

        // Modifiers
        public static event Action<string> OnModifierPicked; // modifierId
        public static event Action<string[]> OnModifierChoicesPresented; // 3 choices

        // Game Flow
        public static event Action OnGameOver;
        public static event Action OnRunStarted;

        // Audio cues
        public static event Action<string> OnPlaySfx; // sfx name

        // Fire methods
        public static void FirePhaseChanged(GamePhase phase) => OnPhaseChanged?.Invoke(phase);
        public static void FireWaveStarted(int wave) => OnWaveStarted?.Invoke(wave);
        public static void FireWaveCompleted(int wave) => OnWaveCompleted?.Invoke(wave);
        public static void FireGoldChanged(float gold) => OnGoldChanged?.Invoke(gold);
        public static void FireBaseHpChanged(int hp) => OnBaseHpChanged?.Invoke(hp);
        public static void FireEntropyChanged(float entropy) => OnEntropyChanged?.Invoke(entropy);
        public static void FireTowerPlaced(string id, int slot, Vector2 pos) => OnTowerPlaced?.Invoke(id, slot, pos);
        public static void FireTowerRemoved(string id) => OnTowerRemoved?.Invoke(id);
        public static void FireTowerUpgraded(string id, int path, int level) => OnTowerUpgraded?.Invoke(id, path, level);
        public static void FireMergeComplete(string kind, string id, int tier) => OnMergeComplete?.Invoke(kind, id, tier);
        public static void FireTowerSelected(string id) => OnTowerSelected?.Invoke(id);
        public static void FireEnemySpawned(string id, string typeId, Vector2 pos) => OnEnemySpawned?.Invoke(id, typeId, pos);
        public static void FireEnemyKilled(string id, Vector2 pos) => OnEnemyKilled?.Invoke(id, pos);
        public static void FireEnemyLeaked(string id) => OnEnemyLeaked?.Invoke(id);
        public static void FireEnemyDamaged(string id, Vector2 pos, float amt, DamageType t) => OnEnemyDamaged?.Invoke(id, pos, amt, t);
        public static void FireProjectileFired(string id, Vector2 from, Vector2 to, string kind) => OnProjectileFired?.Invoke(id, from, to, kind);
        public static void FireProjectileHit(string id, Vector2 pos) => OnProjectileHit?.Invoke(id, pos);
        public static void FireAbilityActivated(string id) => OnAbilityActivated?.Invoke(id);
        public static void FireAbilityTargeted(string id, Vector2 pos) => OnAbilityTargeted?.Invoke(id, pos);
        public static void FireModifierPicked(string id) => OnModifierPicked?.Invoke(id);
        public static void FireModifierChoicesPresented(string[] choices) => OnModifierChoicesPresented?.Invoke(choices);
        public static void FireGameOver() => OnGameOver?.Invoke();
        public static void FireRunStarted() => OnRunStarted?.Invoke();
        public static void FirePlaySfx(string name) => OnPlaySfx?.Invoke(name);

        /// <summary>Unsubscribe all listeners. Call on scene unload.</summary>
        public static void ClearAll()
        {
            OnPhaseChanged = null;
            OnWaveStarted = null;
            OnWaveCompleted = null;
            OnGoldChanged = null;
            OnBaseHpChanged = null;
            OnEntropyChanged = null;
            OnTowerPlaced = null;
            OnTowerRemoved = null;
            OnTowerUpgraded = null;
            OnMergeComplete = null;
            OnTowerSelected = null;
            OnEnemySpawned = null;
            OnEnemyKilled = null;
            OnEnemyLeaked = null;
            OnEnemyDamaged = null;
            OnProjectileFired = null;
            OnProjectileHit = null;
            OnAbilityActivated = null;
            OnAbilityTargeted = null;
            OnModifierPicked = null;
            OnModifierChoicesPresented = null;
            OnGameOver = null;
            OnRunStarted = null;
            OnPlaySfx = null;
        }
    }
}
