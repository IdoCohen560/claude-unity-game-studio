using System.IO;
using UnityEngine;
using RodentDefense.GameLogic;

namespace RodentDefense.Persistence
{
    /// <summary>
    /// JSON save/load to Application.persistentDataPath.
    /// Replaces LocalStorage from the web version.
    /// </summary>
    public class SaveManager
    {
        private const string META_FILE = "meta_v2.json";
        private const string RUN_FILE = "run_v3.json";

        private static string MetaPath => Path.Combine(Application.persistentDataPath, META_FILE);
        private static string RunPath => Path.Combine(Application.persistentDataPath, RUN_FILE);

        public MetaProgressionSave LoadMeta()
        {
            if (!File.Exists(MetaPath))
                return new MetaProgressionSave();

            string json = File.ReadAllText(MetaPath);
            return JsonUtility.FromJson<MetaProgressionSave>(json) ?? new MetaProgressionSave();
        }

        public void SaveMeta(MetaProgressionSave meta)
        {
            string json = JsonUtility.ToJson(meta, true);
            File.WriteAllText(MetaPath, json);
        }

        public SerializedGameState LoadRun()
        {
            if (!File.Exists(RunPath))
                return null;

            string json = File.ReadAllText(RunPath);
            return JsonUtility.FromJson<SerializedGameState>(json);
        }

        public void SaveRun(SerializedGameState state)
        {
            if (state == null)
            {
                if (File.Exists(RunPath))
                    File.Delete(RunPath);
                return;
            }

            string json = JsonUtility.ToJson(state, true);
            File.WriteAllText(RunPath, json);
        }

        public bool HasSavedRun()
        {
            return File.Exists(RunPath);
        }

        /// <summary>
        /// Persist run results to meta progression.
        /// </summary>
        public void PersistRunResults(
            MetaProgressionSave meta,
            int wavesCleared, int kills,
            float xpMul, Core.DifficultyMode difficulty,
            SerializedGameState state)
        {
            meta.TotalXp += MetaProgressionCalc.ComputeRunXp(wavesCleared, kills, xpMul);
            meta.QuantumCores += MetaProgressionCalc.ComputeQuantumCores(wavesCleared);
            meta.RunsPlayed++;
            meta.TotalKills += kills;

            if (wavesCleared > meta.HighestWave)
                meta.HighestWave = wavesCleared;

            // Update collection
            foreach (var tower in state.Slots)
            {
                if (tower != null && !meta.Collection.TowersEncountered.Contains(tower.TowerKind))
                    meta.Collection.TowersEncountered.Add(tower.TowerKind);
            }
            foreach (var bench in state.Bench)
            {
                if (!meta.Collection.TowersEncountered.Contains(bench.TowerKind))
                    meta.Collection.TowersEncountered.Add(bench.TowerKind);
            }
            foreach (var modId in state.ActiveModifierIds)
            {
                if (!meta.Collection.ModifiersChosen.Contains(modId))
                    meta.Collection.ModifiersChosen.Add(modId);
            }

            SaveMeta(meta);
        }
    }
}
