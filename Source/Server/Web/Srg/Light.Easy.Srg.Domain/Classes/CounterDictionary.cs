namespace Light.Easy.Srg.Domain.Classes
{
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    public class CounterDictionary<TKey> : SynchronizedObject<Dictionary<TKey, ulong>>
    {
        public CounterDictionary() : base()
        {
            base.container = new Dictionary<TKey, ulong>();
        }


        public Dictionary<string, ulong> ToStatisticsDictionary()
        {
            var result = new Dictionary<string, ulong>();

            Operate((x) =>
            {
                foreach (var pair in this.container)
                {
                    result[pair.Key.ToString()] = pair.Value;
                }
            });

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Increment(TKey key, ulong value)
        {
            lock (lockObject)
            {
                if (!this.container.ContainsKey(key))
                {
                    this.container[key] = value;
                    return;
                }

                this.container[key] += value;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Increment(TKey key, int value) => Increment(key, (ulong)value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Increment(TKey key) => Increment(key, 1ul);
    }
}
