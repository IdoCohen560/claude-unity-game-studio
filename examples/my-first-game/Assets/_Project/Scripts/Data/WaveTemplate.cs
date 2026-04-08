using System;
using UnityEngine;

namespace RodentDefense.Data
{
    [CreateAssetMenu(fileName = "Wave_00", menuName = "RodentDefense/Wave Template")]
    public class WaveTemplate : ScriptableObject
    {
        [Header("Wave Info")]
        public int WaveIndex;
        public string ArcName;
        public bool IsBossWave;

        [Header("Spawn Config")]
        public float SpawnInterval = 1f;
        public int BonusGold;
        public WaveEntry[] Entries;
    }

    [Serializable]
    public struct WaveEntry
    {
        public string EnemyTypeId;
        public int Count;
        public float DelayBefore; // seconds delay before this group starts
    }
}
