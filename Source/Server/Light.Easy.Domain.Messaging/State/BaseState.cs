namespace Light.Easy.Domain.Messaging.State
{
    using Automatonymous;
    using System;

    public class BaseState : SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        public string CurrentState { get; set; }
    }
}
