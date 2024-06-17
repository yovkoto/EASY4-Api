namespace Light.Easy.Domain.Messaging.State.Brand
{
    using System;
    using Light.Easy.Domain.Data.DTO;
    using MassTransit;

    public class Brand : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public BrandDTO Products { get; set; }

        public Guid BrandRequestListenerId { get; set; }

        public int CurrentState { get; set; }
    }
}
