namespace Light.Easy.Epos.Domain.Model
{
    using MassTransit;
    using MongoDB.Bson.Serialization;
    using MongoDB.Bson.Serialization.Serializers;
    using System;

    public class EposState : SagaStateMachineInstance, ISagaVersion
    {
        public Guid CorrelationId { get; set; }

        /// <summary>
        /// The epos taskid.
        /// </summary>
        public string TaskId { get; set; }

        public int CurrentState { get; set; }

        public Guid? ExpirationId { get; set; }

        public int Version { get; set; }
    }

    public class EposStateClassMap : BsonClassMap<EposState>
    {
        public EposStateClassMap()
        {
            this.AutoMap();
            this.MapIdProperty(x => x.CorrelationId).SetSerializer(new GuidSerializer(MongoDB.Bson.GuidRepresentation.CSharpLegacy));
        }
    }
}
