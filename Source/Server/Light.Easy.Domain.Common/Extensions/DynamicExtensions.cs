namespace Light.Easy.Domain.Common.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Reflection;
    using System.Linq;

    public static class DynamicExtensions
    {
        public static dynamic ToDynamic<T>(this T obj)
        {
            IDictionary<string, object> expando = new ExpandoObject();

            foreach (var propertyInfo in typeof(T).GetProperties())
            {
                var currentValue = propertyInfo.GetValue(obj);

                expando.Add(propertyInfo.Name, currentValue);
            }

            return expando as ExpandoObject;
        }

        public static T FromDynamic<T>(this IDictionary<string, object> obj)
            where T : new()
        {
            T res = new T();

            IList<PropertyInfo> props = new List<PropertyInfo>(res.GetType().GetProperties());

            foreach (var key in obj.Keys)
            {
                var prop = props.Where(x => x.Name.ToLower() == key.ToLower()).FirstOrDefault();

                if (prop != null)
                {
                    object value = obj[key];

                    prop.SetValue(res,
                        value, //value == null ? null : Convert.ChangeType(sValue, p.PropertyType),
                        null);
                }
            }

            return res;
        }

        public static T AppendProperty<T>(this T obj, string name, object value)
            where T : new()
        {
            var dyn = (dynamic) obj.ToDynamic<T>();

            var dict = ((IDictionary<string, object>)dyn);

            if(dict.ContainsKey(name))
                dict[name] = value;
            else 
                dict.Add(name, value);

            return dict.FromDynamic<T>();
        }
    }
}
