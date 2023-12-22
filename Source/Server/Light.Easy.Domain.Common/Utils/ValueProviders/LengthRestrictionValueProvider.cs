namespace Light.Easy.Domain.Common.Utils.ValueProviders
{
    using System.Reflection;
    using Light.Easy.Domain.Common.Attributes;
    using Newtonsoft.Json.Serialization;

    public class LengthRestrictionValueProvider : IValueProvider
    {
        private IValueProvider defaultProvider;
        private string propName;

        public LengthRestrictionValueProvider(IValueProvider defaultProvider, string propName)
        {
            this.defaultProvider = defaultProvider;
            this.propName = propName;
        }

        public object GetValue(object target)
        {
            var value = this.defaultProvider.GetValue(target);

            var objectType = target.GetType();

            var attribute = objectType
                .GetProperty(this.propName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase)?
                .GetCustomAttribute(typeof(LogReduceAttribute), false);

            this.
            if (attribute != null && (attribute as LogReduceAttribute).LogLength)
            {
                value = $"length:{value.ToString().Length}";
            }

            return value;
        }

        public void SetValue(object target, object value)
        {
            var objectType = target.GetType();
            var attribute = objectType
                .GetProperty(this.propName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase)?
                .GetCustomAttribute(typeof(LogReduceAttribute), false);

            if (attribute != null && (attribute as LogReduceAttribute).LogLength)
            {
                this.defaultProvider.SetValue(target, $"length:{value.ToString().Length}");
            }
            else
            {
                this.defaultProvider.SetValue(target, value);
            }
        }
    }
}
