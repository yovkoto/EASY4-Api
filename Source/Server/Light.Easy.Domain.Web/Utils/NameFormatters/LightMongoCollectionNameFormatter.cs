namespace Light.Easy.Domain.Web.Utils.NameFormatters
{
    using System;
    using MassTransit.Metadata;
    using MassTransit.MongoDbIntegration.Saga.CollectionNameFormatters;
    using MassTransit.Saga;

    public class LightMongoCollectionNameFormatter : ICollectionNameFormatter
    {
        static readonly char[] _removeChars = { '.', '+' };

        string FormatName(Type type)
        {
            var name = string.Join(".", TypeMetadataCache.GetShortName(type).Split(_removeChars));

            return name;
        }

        public virtual string SanitizeName(string name)
        {
            return name.ToLower();
        }

        public string Saga<TSaga>()
            where TSaga : ISaga
        {
            const string saga = "Saga";

            var sagaName = this.FormatName(typeof(TSaga));

            if (sagaName.EndsWith(saga, StringComparison.InvariantCultureIgnoreCase))
            {
                sagaName = sagaName.Substring(0, sagaName.Length - saga.Length);
            }

            return this.SanitizeName(sagaName);
        }
    }
}
