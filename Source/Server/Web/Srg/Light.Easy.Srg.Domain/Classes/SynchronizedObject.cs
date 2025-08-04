namespace Light.Easy.Srg.Domain.Classes
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    public class SynchronizedObject<T>
    {
        private object lockObject = new object();
        private T container;

        public T Value
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                lock (lockObject)
                {
                    return container;
                }
            }
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set
            {
                lock (lockObject)
                {
                    container = value;
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Operate(Action<T> action)
        {
            lock (lockObject)
            {
                action(container);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T OperateAndRetrieve(Action action)
        {
            lock (lockObject)
            {
                action();
                return container;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Mutate(Func<T, T> mutator)
        {
            lock (lockObject)
            {
                container = mutator(container);
            }
        }

        public Dictionary<K, V> CloneDictionary<K, V>()
        {
            var result = new Dictionary<K, V>();

            Operate((x) =>
            {
                var asDictionary = x as Dictionary<K, V>;
                if (asDictionary != null)
                {
                    foreach (var pair in asDictionary)
                    {
                        result[pair.Key] = pair.Value;
                    }
                }
            });

            return result;
        }
    }
}