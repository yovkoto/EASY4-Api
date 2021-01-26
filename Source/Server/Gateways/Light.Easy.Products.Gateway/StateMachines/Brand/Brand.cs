namespace Light.Easy.Products.Gateway.StateMachines.Brand
{
    using Automatonymous;
    using Light.Easy.Domain.Data.DTO;
    using System;

    public class Brand :
        SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        public BrandDTO Products { get; set; }

        public Guid BrandRequestListenerId { get; set; }

        public int CurrentState { get; set; }
    }
}
