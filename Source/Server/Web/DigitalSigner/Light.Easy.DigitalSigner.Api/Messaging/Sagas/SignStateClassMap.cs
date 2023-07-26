namespace Light.Easy.DigitalSigner.Api.Messaging.Sagas
{
    using MongoDB.Bson.Serialization;
    using MongoDB.Bson.Serialization.Serializers;

    public class SignStateClassMap : BsonClassMap<SignState>
    {
        public SignStateClassMap()
        {
            this.AutoMap();
            this.MapIdProperty(x => x.CorrelationId).SetSerializer(new GuidSerializer(MongoDB.Bson.GuidRepresentation.CSharpLegacy));
        }
    }
}
