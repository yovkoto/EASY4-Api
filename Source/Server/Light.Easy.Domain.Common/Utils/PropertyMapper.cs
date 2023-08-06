namespace Light.Easy.Domain.Common.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    public static class PropertyMapper
    {
        public static void ApplyPropertyModel<T>(this T target, PropertyMapperModel data) where T : class
        {
            if (target == null)
            {
                return;
            }

            Type targetType = target.GetType();

            IList<PropertyInfo> props = new List<PropertyInfo>(targetType.GetProperties());

            foreach (var d in data.Properties)
            {
                var p = props.Where(x => x.Name.ToLower() == d.Key.ToLower()).FirstOrDefault();

                if (p != null)
                {
                    if (p.PropertyType == typeof(Int32) || p.PropertyType == typeof(string))
                    {
                        string sValue = d.Value == null ? null : d.Value.ToString().Trim();

                        p.SetValue(
                            target,
                                d.Value == null ? null : Convert.ChangeType(sValue, p.PropertyType),
                                null);
                    }
                    else if (p.PropertyType == typeof(System.DateTime) || p.PropertyType == typeof(DateTime?))
                    {
                        p.SetValue(
                            target,
                                d.Value == null ? null : d.Value,
                                null);
                    }
                    else if (p.PropertyType == typeof(System.Boolean))
                    {
                        p.SetValue(
                            target,
                                d.Value == null ? null : d.Value,
                                null);
                    }
                }
            }
        }
    }

    public class PropertyMapperModel
    {
        public object Id { get; set; }

        public Dictionary<string, object> Properties { get; set; }

    }
}
