namespace Light.Easy.Domain.Common.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Reflection;

    public static class EnumExtensions
    {
        public static T ToEnum<T>(this string value)
        {
            return (T)Enum.Parse(typeof(T), value, true);
        }

        public static T ToEnum<T>(this string value, T defaultValue) where T : struct
        {
            if (string.IsNullOrEmpty(value))
            {
                return defaultValue;
            }

            T result;
            return Enum.TryParse<T>(value, true, out result) ? result : defaultValue;
        }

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

        public static T AddRemove<T>(this T target, T value)
            where T : System.Enum
        {
            int t = Convert.ToInt32(target);
            int v = Convert.ToInt32(value);

            if (v < 0)
            {
                t &= ~v;
            }
            else
            {
                t |= v;
            }

            target = (T)(object)t;

            return target;
        }

        public static string GetDescription(this Enum value)
        {
            var type = value.GetType();
            string name = Enum.GetName(type, value);
            if (name != null)
            {
                var field = type.GetField(name);
                if (field != null)
                {
                    var attr = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;
                    if (attr != null)
                    {
                        return attr.Description;
                    }
                }
            }

            return null;
        }
    }
}
