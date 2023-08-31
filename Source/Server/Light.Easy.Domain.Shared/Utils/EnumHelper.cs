namespace Light.Easy.Domain.Shared.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class EnumHelper
    {
        public static IEnumerable<T> GetValues<T>()
        {
            // Can't use type constraints on value types, so have to do check like this
            if (typeof(T).BaseType != typeof(Enum))
            {
                throw new ArgumentException("T must be of type System.Enum");
            }

            return Enum.GetValues(typeof(T)).Cast<T>();
        }

        public static IEnumerable<T> GetCheckedEnumerable<T>(T input) where T : Enum
        {
            foreach (Enum value in Enum.GetValues(input.GetType()))
                if ((input).HasFlag(value))
                    yield return (T)(object)value;
        }

        public static IEnumerable<T> GetChecked<T>(T input) where T : Enum
        {
            List<T> res = new List<T>();

            foreach (Enum value in Enum.GetValues(input.GetType()))
                if ((input).HasFlag(value))
                    res.Add((T)(object)value);

            return res;
        }
    }
}
