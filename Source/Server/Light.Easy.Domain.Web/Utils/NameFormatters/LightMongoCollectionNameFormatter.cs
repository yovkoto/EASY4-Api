namespace Light.Easy.Domain.Web.Utils.NameFormatters
{
    using MassTransit;
    using MassTransit.Metadata;
    using MassTransit.MongoDbIntegration;
    using System;

    public class LightMongoCollectionNameFormatter : ICollectionNameFormatter
    {
        private static readonly char[] RemoveChars = { '.', '+' };

        public virtual string SanitizeName(string name) => name.ToLower();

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

        public string Collection<TCollection>()
            where TCollection : class
        {
            var collectionName = this.FormatName(typeof(TCollection));
            return this.SanitizeName(collectionName);
        }

        private string FormatName(Type type) => string.Join(".", TypeMetadataCache.GetShortName(type).Split(RemoveChars));
    }
}
