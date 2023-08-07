namespace Light.Easy.Domain.Shared.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Reflection;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Error;
    using static Light.Easy.Domain.Common.Constants;

    public static class CsvMapper
    {
        public static void MapCsv<T>(
            this T target,
            int offset,
            int max,
            IList<string> data)
        {
            Type targetType = target.GetType();

            int current = 0;

            IList<PropertyInfo> props = new List<PropertyInfo>(targetType.GetProperties());

            foreach (var p in props)
            {
                var idx = props.IndexOf(p);

                // will skip the id field in the first implementation
                if (idx < offset)
                {
                    continue;
                }

                if (current >= max)
                {
                    return;
                }

                var attr = AttributeHelper.GetAttribute<CsvMapAttribute>(p);

                if (p.PropertyType == typeof(string) || p.PropertyType == typeof(DateTime) || p.PropertyType == typeof(DateTime?))
                {
                    var value = CsvHelper.GetValue(data, current, p, attr);

                    if (value != null)
                    {
                        string sValue = value == null ? null : value.ToString().Trim();

                        p.SetValue(
                            target,
                            value == null ? null : Convert.ChangeType(sValue, p.PropertyType),
                            null);
                    }

                    current++;
                }
            }
        }
    }

    public class CsvHelper
    {
        public static object GetValue(
            IList<string> data,
            int index,
            PropertyInfo prop,
            CsvMapAttribute attrib)
        {
            if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
            {
                return GetDateTime(data[index], attrib);
            }
            else if (prop.PropertyType == typeof(string))
            {
                return data[index];
            }
            else
            {
                throw new EasyException(ErrorCodes.Internal.NotImplemented);
            }
        }

        static object GetDateTime(string value, CsvMapAttribute attrib)
        {
            var s = attrib != null && attrib.Trunkate > 0 ? value.Substring(0, attrib.Trunkate) : value;

            if (s != null)
            {
                DateTime d;

                if (DateTime.TryParseExact(s, attrib.Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                {
                    return d;
                }
            }

            return null;
        }

        public static List<List<string>> ParseScv(string raw, string rowDelimiter = "\n", string columnDelimiter = ",")
        {
            List<List<string>> res = new List<List<string>>();

            if (raw != null)
            {
                var all = raw.Split(rowDelimiter);

                foreach (var a in all)
                {
                    res.Add(a.Split(columnDelimiter).ToList());
                }
            }

            return res;
        }

        /// <summary>
        /// Will return true if atleast one item in the given list is not null
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        public static bool IsRowValid(List<string> row)
        {
            foreach (var s in row)
            {
                if (!string.IsNullOrEmpty(s))
                {
                    return true;
                }
            }

            return false;
        }
    }

    public class CsvMapAttribute : Attribute
    {
        public int Trunkate { get; set; }

        public string Format { get; set; }
    }
}
