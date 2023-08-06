namespace Light.Easy.Domain.Common.Extensions
{
    using System;
    using System.Linq;

    public static class ArrayExtension
    {
        public static T[] Initialize<T>(int length, T initialValue)
        {
            var data = (new T[length]).ToList();

            for (int i = 0; i < length; i++)
            {
                data[i] = initialValue;
            }

            // data.ForEach(x => x = initialValue);

            return data.ToArray();
        }

        public static void Append<T>(ref T[] target, T item)
        {
            if (target == null)
            {
                target = new T[0];
            }

            Array.Resize(ref target, target.Length + 1);

            target[target.Length - 1] = item;
        }
    }
}
