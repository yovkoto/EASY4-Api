namespace Light.Easy.Epos.Domain.Model
{
    using System;
    using Automatonymous;
    using MassTransit.Saga;
    using MongoDB.Bson.Serialization;
    using MongoDB.Bson.Serialization.Serializers;

    public class EposState : SagaStateMachineInstance, ISagaVersion
    {
        public Guid CorrelationId { get; set; }

        /// <summary>
        /// The operationcontext.id.
        /// </summary>
        public string OperationId { get; set; }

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
