namespace Light.Easy.Web.Store.Consumers.Listener
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Data.DTO;
    using MassTransit;

    public class BrandRequestListener : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public List<(Guid Id, BrandDTO Brand)> BrandResponses { get; set; }

        public List<(Guid RequestId, Guid? ExpirationTokenId)> ScheduleRequests { get; set; }

        public int CurrentState { get; set; }
    }
}
