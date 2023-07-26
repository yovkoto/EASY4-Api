namespace Light.Easy.Domain.Common.Utils
{
    using System;
    using System.Collections.Generic;

    public static class EnumExtensions
    {
        public static IEnumerable<T> ToList<T>(this T data)
            where T : System.Enum
        {
            foreach (var e in Enum.GetValues(typeof(T)))
            {
                if (data.HasFlag((T)e))
                {
                    yield return (T)e;
                }
            }
        }

        public static IEnumerable<T> All<T>(this T data)
            where T : System.Enum
        {
            foreach (var e in Enum.GetValues(typeof(T)))
            {
                yield return (T)e;
            }
        }
    }
}
