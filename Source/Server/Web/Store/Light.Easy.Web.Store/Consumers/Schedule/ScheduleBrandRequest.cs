namespace Light.Easy.Web.Store.Consumers.Schedule
{
    using System;
    using Automatonymous;

    public class ScheduleBrandRequest : SagaStateMachineInstance, MassTransit.Saga.ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public Guid? ExpirationTokenId { get; set; }

        public Guid RequestId { get; set; }

        public Guid RequestListenerId { get; set; }

        public int CurrentState { get; set; }
    }
}
