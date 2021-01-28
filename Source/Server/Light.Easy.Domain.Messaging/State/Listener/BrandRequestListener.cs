namespace Light.Easy.Domain.Messaging.State.Listener
{
    using Automatonymous;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;

    public class BrandRequestListener :
        SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        public List<(Guid Id, BrandDTO Brand)> BrandResponses { get; set; }

        public List<(Guid RequestId, Guid? ExpirationTokenId)> ScheduleRequests { get; set; }

        public int CurrentState { get; set; }
    }
}
