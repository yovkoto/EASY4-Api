namespace Light.Easy.Domain.Messaging.State.Brand
{
    using System;
    using Automatonymous;
    using Light.Easy.Domain.Data.DTO;

    public class Brand : SagaStateMachineInstance, MassTransit.Saga.ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public BrandDTO Products { get; set; }

        public Guid BrandRequestListenerId { get; set; }

        public int CurrentState { get; set; }
    }
}
