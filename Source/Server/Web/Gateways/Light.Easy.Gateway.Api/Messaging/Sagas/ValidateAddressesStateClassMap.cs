namespace Light.Easy.Gateway.Api.Messaging.Sagas
{
    using MongoDB.Bson.Serialization;
    using MongoDB.Bson.Serialization.Serializers;

    public class ValidateAddressesStateClassMap : BsonClassMap<ValidateAddressesState>
    {
        public ValidateAddressesStateClassMap()
        {
            this.AutoMap();
            this.MapIdProperty(x => x.CorrelationId).SetSerializer(new GuidSerializer(MongoDB.Bson.GuidRepresentation.CSharpLegacy));
        }
    }
}
