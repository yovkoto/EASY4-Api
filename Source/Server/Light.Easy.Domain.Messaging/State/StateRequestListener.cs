using Automatonymous;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.State
{
    public class BrandRequestListener :
        SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        public List<(Guid id, string isSucceeded)> Responses { get; set; } = new List<(Guid id, string isSucceeded)>();

        public List<(Guid requestId, Guid? ExpirationTokenId)> ScheduleRequests { get; set; } = new List<(Guid requestId, Guid? ExpirationTokenId)>();

        public int CurrentState { get; set; }
    }
}
