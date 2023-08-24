namespace Light.Easy.Dsl.Web.Messaging.StateMachines
{
    using System;
    using Automatonymous;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Dsl.Domain.Dtos.Requests;
    using MassTransit;
    using MassTransit.Saga;

    public class DslStateMachine : MassTransitStateMachine<DslState>
    {
        public DslStateMachine()
        {
            this.InstanceState(x => x.CurrentState);
            this.Event(() => this.LoginStartRequestEvent, x => x.CorrelateById(c => c.Message.Id).SelectId(c => c.Message.Id));

            this.Initially(
                this.When(this.LoginStartRequestEvent).Then(x =>
                {
                    x.Instance.OrderId = EposContractId.Generate(x.Data.model.Void, EEposRequestType.DslLogin);
                    x.Data.model.OrderId = x.Instance.OrderId;

                    // x.Publish<LoginCustomerRequestDto>(x.Data.model);
                    // x.Instance.CallbackPostUrl = x.Data.Callback;
                    // if (!x.TryGetPayload(out SagaConsumeContext<SignState, SignStartRequestMessage> payload))
                    // {
                    //     throw new Exception("Unable to retrieve required payload for callback data.");
                    // }
                    // x.Instance.RequestId = payload.RequestId;
                    // x.Instance.ResponseAddress = payload.ResponseAddress;
                })
                .PublishAsync(context => context.Init<LoginCustomerRequestDto>(context.Data.model))
                .TransitionTo(this.WaitForCustomerLogin));
        }

        public State WaitForCustomerLogin { get; private set; }

        public Event<OperationContextTyped<LoginCustomerRequestDto>> LoginStartRequestEvent { get; private set; }
    }

    public class DslState : SagaStateMachineInstance, ISagaVersion
    {
        public Guid CorrelationId { get; set; } // its the ProcessId

        public int Version { get; set; }

        public int CurrentState { get; set; }

        public string OrderId { get; set; }
    }
}
