using Automatonymous;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.State
{
    public class ScheduleRequest : 
        SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        public Guid? ExpirationTokenId { get; set; }

        public Guid RequestId { get; set; }

        public Guid RequestListenerId { get; set; }

        public int CurrentState { get; set; }
    }
}
