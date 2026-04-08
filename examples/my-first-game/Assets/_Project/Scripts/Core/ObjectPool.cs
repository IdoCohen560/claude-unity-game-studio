using System;
using System.Collections.Generic;
using UnityEngine;

namespace RodentDefense.Core
{
    /// <summary>
    /// Generic GameObject pool. Pre-warms on init, grows on demand.
    /// </summary>
    public class ObjectPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Queue<T> _available = new();
        private readonly HashSet<T> _active = new();

        public int ActiveCount => _active.Count;
        public int AvailableCount => _available.Count;

        public ObjectPool(T prefab, Transform parent, int prewarm = 0)
        {
            _prefab = prefab;
            _parent = parent;

            for (int i = 0; i < prewarm; i++)
            {
                var instance = UnityEngine.Object.Instantiate(_prefab, _parent);
                instance.gameObject.SetActive(false);
                _available.Enqueue(instance);
            }
        }

        public T Get()
        {
            T instance;
            if (_available.Count > 0)
            {
                instance = _available.Dequeue();
            }
            else
            {
                instance = UnityEngine.Object.Instantiate(_prefab, _parent);
            }

            instance.gameObject.SetActive(true);
            _active.Add(instance);
            return instance;
        }

        public void Return(T instance)
        {
            if (instance == null) return;
            _active.Remove(instance);
            instance.gameObject.SetActive(false);
            _available.Enqueue(instance);
        }

        public void ReturnAll()
        {
            foreach (var item in _active)
            {
                if (item != null)
                {
                    item.gameObject.SetActive(false);
                    _available.Enqueue(item);
                }
            }
            _active.Clear();
        }

        /// <summary>Iterate active instances (for update loops).</summary>
        public IEnumerable<T> ActiveInstances => _active;
    }
}
