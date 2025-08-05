namespace Light.Easy.Srg.Domain.Classes.ThreadSafe
{
    using System;
    using System.Runtime.CompilerServices;

    public class SynchronizedObject<T>
    {
        protected object lockObject = new object();
        protected T container;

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
        public void Operate(Action action)
        {
            lock (lockObject)
            {
                action();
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

    }
}