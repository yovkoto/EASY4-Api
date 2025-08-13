namespace Light.Easy.Srg.Domain.Classes.ThreadSafe
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.CompilerServices;

    public class SynchronizedDictionary<TKey, TValue> : SynchronizedObject<Dictionary<TKey, TValue>>
    {
        public TValue this[TKey key]
        {
            get => RetrieveOrDefault(key);
            set => Set(key, value);
        }

        public int Count
        {
            get
            {
                lock (lockObject)
                {
                    return container.Count;
                }
            }
        }

        public SynchronizedDictionary() : base()
        {
            container = new Dictionary<TKey, TValue>();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Set(TKey key, TValue value)
        {
            lock (lockObject)
            {
                container[key] = value;
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsUnsafe(TKey key)
        {
            return container.ContainsKey(key);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(TKey key)
        {
            lock (lockObject)
            {
                return ContainsUnsafe(key);
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void RemoveUnsafe(TKey key)
        {
            if (container.ContainsKey(key))
            {
                container.Remove(key);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Remove(TKey key)
        {
            lock (lockObject)
            {
                RemoveUnsafe(key);
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void RemoveByValue(TValue value)
        {
            lock (lockObject)
            {
                var keys = container
                                    .Where(x => x.Value.Equals(value))
                                    .Select(x => x.Key)
                                    .ToArray();

                if (keys.Any())
                {
                    foreach (var key in keys)
                    {
                        container.Remove(key);
                    }
                }
            };
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TValue Retrieve(TKey key)
        {
            lock (lockObject)
            {
                return container[key];
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TValue RetrieveOrDefaultUnsafe(TKey key)
        {
            if (container.ContainsKey(key))
            {
                return container[key];
            }

            return default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TValue RetrieveOrDefault(TKey key)
        {
            lock (lockObject)
            {
                return RetrieveOrDefaultUnsafe(key);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Clear()
        {
            lock (lockObject)
            {
                container.Clear();
            };
        }
    }
}
