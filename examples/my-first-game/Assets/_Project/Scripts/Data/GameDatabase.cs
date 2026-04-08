using System.Collections.Generic;
using UnityEngine;
using RodentDefense.Core;

namespace RodentDefense.Data
{
    [CreateAssetMenu(fileName = "GameDatabase", menuName = "RodentDefense/Game Database")]
    public class GameDatabase : ScriptableObject
    {
        [Header("Content")]
        public TowerDef[] AllTowers;
        public EnemyDef[] AllEnemies;
        public ModifierDef[] AllModifiers;
        public WaveTemplate[] AllWaves;
        public MapDef[] AllMaps;
        public AbilityDef[] AllAbilities;
        public DifficultyDef[] AllDifficulties;

        // Runtime lookup caches
        private Dictionary<string, TowerDef> _towerLookup;
        private Dictionary<string, EnemyDef> _enemyLookup;
        private Dictionary<string, ModifierDef> _modifierLookup;
        private Dictionary<string, MapDef> _mapLookup;
        private Dictionary<string, AbilityDef> _abilityLookup;
        private Dictionary<DifficultyMode, DifficultyDef> _difficultyLookup;

        public void Initialize()
        {
            _towerLookup = new Dictionary<string, TowerDef>();
            foreach (var t in AllTowers) _towerLookup[t.TowerId] = t;

            _enemyLookup = new Dictionary<string, EnemyDef>();
            foreach (var e in AllEnemies) _enemyLookup[e.EnemyTypeId] = e;

            _modifierLookup = new Dictionary<string, ModifierDef>();
            foreach (var m in AllModifiers) _modifierLookup[m.ModifierId] = m;

            _mapLookup = new Dictionary<string, MapDef>();
            foreach (var m in AllMaps) _mapLookup[m.MapId] = m;

            _abilityLookup = new Dictionary<string, AbilityDef>();
            foreach (var a in AllAbilities) _abilityLookup[a.AbilityId] = a;

            _difficultyLookup = new Dictionary<DifficultyMode, DifficultyDef>();
            foreach (var d in AllDifficulties) _difficultyLookup[d.Mode] = d;
        }

        public TowerDef GetTower(string id) => _towerLookup.GetValueOrDefault(id);
        public EnemyDef GetEnemy(string id) => _enemyLookup.GetValueOrDefault(id);
        public ModifierDef GetModifier(string id) => _modifierLookup.GetValueOrDefault(id);
        public MapDef GetMap(string id) => _mapLookup.GetValueOrDefault(id);
        public AbilityDef GetAbility(string id) => _abilityLookup.GetValueOrDefault(id);
        public DifficultyDef GetDifficulty(DifficultyMode mode) => _difficultyLookup.GetValueOrDefault(mode);

        public TowerDef[] GetTowersByElement(TowerElement element)
        {
            var result = new List<TowerDef>();
            foreach (var t in AllTowers)
                if (t.Element == element) result.Add(t);
            return result.ToArray();
        }
    }
}
