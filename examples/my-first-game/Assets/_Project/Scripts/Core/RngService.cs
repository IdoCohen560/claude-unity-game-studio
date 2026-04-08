using System;
using System.Collections.Generic;

namespace RodentDefense.Core
{
    /// <summary>
    /// Deterministic XORShift32 RNG. Serializable for save/load.
    /// Direct port from TypeScript RngService.
    /// </summary>
    [Serializable]
    public class RngService
    {
        private uint _state;

        public RngService(int seed)
        {
            _state = seed == 0 ? 0x12345678u : (uint)seed;
        }

        public uint GetState() => _state;

        public void SetState(uint s) => _state = s;

        /// <summary>Returns a float in [0, 1).</summary>
        public float Float()
        {
            _state ^= _state << 13;
            _state ^= _state >> 17;
            _state ^= _state << 5;
            return _state / 4294967296f;
        }

        /// <summary>Returns int in [min, max).</summary>
        public int Int(int min, int max)
        {
            return min + (int)(Float() * (max - min));
        }

        /// <summary>Picks an item using cumulative weights.</summary>
        public T PickWeighted<T>(IReadOnlyList<T> items, IReadOnlyList<int> weights)
        {
            float total = 0f;
            for (int i = 0; i < weights.Count; i++)
                total += weights[i];

            float r = Float() * total;
            float cumulative = 0f;
            for (int i = 0; i < items.Count; i++)
            {
                cumulative += weights[i];
                if (r < cumulative)
                    return items[i];
            }
            return items[items.Count - 1];
        }

        /// <summary>Fisher-Yates shuffle in-place.</summary>
        public void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Int(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
