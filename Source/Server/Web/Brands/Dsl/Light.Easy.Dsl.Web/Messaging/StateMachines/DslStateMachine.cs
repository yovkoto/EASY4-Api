namespace Light.Easy.Dsl.Web.Messaging.StateMachines
{
    using System;
    using Automatonymous;
    using MassTransit.Saga;

    public class DslStateMachine : MassTransitStateMachine<DslState>
    {
        public DslStateMachine()
        {
            this.InstanceState(x => x.CurrentState);
        }
    }

    public class DslState : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public int CurrentState { get; set; }
    }
}
