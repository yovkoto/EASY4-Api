namespace Light.Easy.Products.Gateway.StateMachines.Schedule
{
    using Automatonymous;
    using System;

    public class ScheduleBrandRequest :
        SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        public Guid? ExpirationTokenId { get; set; }

        public Guid BrandRequestId { get; set; }

        public Guid BrandRequestListenerId { get; set; }

        public int CurrentState { get; set; }
    }
}
