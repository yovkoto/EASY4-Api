namespace Light.Easy.Domain.Messaging.State
{
    using Automatonymous;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class BaseState : SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        public string CurrentState { get; set; }
    }
}
