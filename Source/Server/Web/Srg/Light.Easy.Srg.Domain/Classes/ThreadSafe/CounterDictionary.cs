namespace Light.Easy.Srg.Domain.Classes.ThreadSafe
{
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    public class CounterDictionary<TKey> : SynchronizedDictionary<TKey, ulong>
    {
        public CounterDictionary() : base()
        { }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Increment(TKey key, ulong value)
        {
            lock (lockObject)
            {
                if (!container.ContainsKey(key))
                {
                    container[key] = value;
                    return;
                }

                container[key] += value;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Increment(TKey key, int value) => Increment(key, (ulong)value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Increment(TKey key) => Increment(key, 1ul);

        public Dictionary<string, ulong> ToStatisticsDictionary()
        {
            var result = new Dictionary<string, ulong>();

            Operate((x) =>
            {
                foreach (var pair in container)
                {
                    result[pair.Key.ToString()] = pair.Value;
                }
            });

            return result;
        }
    }
}
