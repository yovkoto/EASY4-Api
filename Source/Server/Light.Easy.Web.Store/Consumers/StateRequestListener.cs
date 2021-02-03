namespace Light.Easy.Domain.Messaging.State
{
    using Automatonymous;
    using System;
    using System.Collections.Generic;

    public class RequestListener :
        SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        public Guid? ExpirationTokenId { get; set; }

        public List<(Guid id, string isSucceeded)> Responses { get; set; }

        public List<(Guid requestId, Guid? ExpirationTokenId)> ScheduleRequests { get; set; }

        public int CurrentState { get; set; }
    }
}
