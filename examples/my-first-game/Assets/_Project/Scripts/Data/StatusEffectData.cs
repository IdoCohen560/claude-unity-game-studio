using System;
using RodentDefense.Core;

namespace RodentDefense.Data
{
    [Serializable]
    public struct OnHitEffect
    {
        public StatusType Type;
        public float Duration;
        public float Magnitude;
        public float TickInterval;
        public float Chance; // 0-1 probability
    }

    [Serializable]
    public struct PopChild
    {
        public string EnemyTypeId;
        public int Count;
    }
}
