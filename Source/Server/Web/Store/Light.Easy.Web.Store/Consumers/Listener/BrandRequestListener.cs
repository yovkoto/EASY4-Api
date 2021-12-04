namespace Light.Easy.Web.Store.Consumers.Listener
{
    using Automatonymous;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;

    public class BrandRequestListener : SagaStateMachineInstance, MassTransit.Saga.ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public List<(Guid Id, BrandDTO Brand)> BrandResponses { get; set; }

        public List<(Guid RequestId, Guid? ExpirationTokenId)> ScheduleRequests { get; set; }

        public int CurrentState { get; set; }
    }
}
