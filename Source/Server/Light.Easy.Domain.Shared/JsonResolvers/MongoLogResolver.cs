namespace Light.Easy.Domain.Shared.JsonResolvers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Light.Easy.Domain.Common.Interfaces;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;

    public class MongoLogResolver : DefaultContractResolver
    {
        private List<string> ignoredProperties;

        public MongoLogResolver()
        {
            this.ignoredProperties = this.GetIgnoredProperties();
        }

        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            var prop = base.CreateProperty(member, memberSerialization);

            if (prop == null || !this.ShouldSerialize(member.DeclaringType, prop))
            {
                prop.ShouldSerialize = obj => false;
            }

            return prop;
        }


        private bool ShouldSerialize(Type type, JsonProperty prop)
        {
            var isVirtual = type
                .GetProperty(prop.PropertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
                .GetGetMethod()
                .IsVirtual;

            var isCollection = prop.PropertyType.FullName.StartsWith("System.Collections")
                && prop.PropertyType.GetInterfaces()
                        .Any(i => i.IsGenericType
                            && i.GetGenericTypeDefinition().GetInterface(nameof(IEnumerable)) != null);

            var isIgnored = this.ignoredProperties.Contains(prop.PropertyName);

            return !(isVirtual || isCollection || isIgnored);
        }

        private List<string> GetIgnoredProperties()
        {
            return typeof(IEntityAuto)
                .GetInterfaces()
                .SelectMany(x => x.GetProperties())
                .Select(x => x.Name.ToLower())
                .ToList();
        }
    }
}
