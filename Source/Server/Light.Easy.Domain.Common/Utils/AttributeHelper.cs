namespace Light.Easy.Domain.Common.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Linq;

    public static class AttributeHelper
    {
        public static TValue GetPropertyAttributeValue<T, TOut, TAttribute, TValue>(
            Expression<Func<T, TOut>> propertyExpression,
            Func<TAttribute, TValue> valueSelector)
            where TAttribute : Attribute
        {
            var expression = (MemberExpression)propertyExpression.Body;
            var propertyInfo = (PropertyInfo)expression.Member;
            var attr = propertyInfo.GetCustomAttributes(typeof(TAttribute), true).FirstOrDefault() as TAttribute;
            return attr != null ? valueSelector(attr) : default(TValue);
        }

        public static TAttribute GetAttribute<T, TAttribute>()
            where TAttribute : Attribute
        {
            return typeof(T).GetProperties()
                    .SelectMany(prop => prop.GetCustomAttributes())
                    .OfType<TAttribute>()
                    .FirstOrDefault();
        }

        public static TAttribute GetPropertyAttribute<T, TAttribute>(string name)
            where TAttribute : Attribute
        {
            return typeof(T)
                    .GetProperty(name)
                    .GetCustomAttributes(typeof(TAttribute), false)
                    .OfType<TAttribute>()
                    .FirstOrDefault();
        }
    }
}
