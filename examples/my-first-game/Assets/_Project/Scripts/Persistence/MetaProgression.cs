using System;
using System.Collections.Generic;
using UnityEngine;

namespace RodentDefense.Persistence
{
    [Serializable]
    public class MetaProgressionSave
    {
        public int SchemaVersion = 2;
        public float TotalXp;
        public int QuantumCores;
        public int HighestWave;
        public int RunsPlayed;
        public int TotalKills;
        public CollectionData Collection = new();
    }

    [Serializable]
    public class CollectionData
    {
        public List<string> TowersEncountered = new();
        public List<string> EnemiesEncountered = new();
        public List<string> ModifiersChosen = new();
        public List<string> BossesDefeated = new();
    }

    public static class MetaProgressionCalc
    {
        public static float XpForLevel(int level)
        {
            return level * (level + 1) * 50f;
        }

        public static int GetLevel(float totalXp)
        {
            int level = 0;
            float accumulated = 0;
            while (accumulated + XpForLevel(level + 1) <= totalXp)
            {
                level++;
                accumulated += XpForLevel(level);
            }
            return level;
        }

        public static float ComputeRunXp(int wavesCleared, int kills, float xpMul)
        {
            float xp = wavesCleared * 10f + kills * 0.5f + (wavesCleared / 10f) * 50f;
            return xp * xpMul;
        }

        public static int ComputeQuantumCores(int wavesCleared)
        {
            int cores = wavesCleared / 5;
            if (wavesCleared >= 20) cores += 1;
            if (wavesCleared >= 40) cores += 2;
            if (wavesCleared >= 50) cores += 3;
            return cores;
        }

        public static float CollectionPercent(CollectionData collection)
        {
            int found = collection.TowersEncountered.Count
                      + collection.EnemiesEncountered.Count
                      + collection.ModifiersChosen.Count;
            int total = 23 + 20 + 36; // towers + enemies + modifiers
            return (float)found / total * 100f;
        }
    }
}
