namespace Light.Easy.Srg.Domain.Classes.ThreadSafe
{
    using System.Runtime.CompilerServices;

    public class SynchronizedUlong : SynchronizedObject<ulong>
    {
        public SynchronizedUlong() : base()
        { }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Increment()
        {
            Mutate(x => x + 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Increment(ulong value)
        {
            Mutate(x => x + value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Increment(int value) => Increment((ulong)value);
    }
}
