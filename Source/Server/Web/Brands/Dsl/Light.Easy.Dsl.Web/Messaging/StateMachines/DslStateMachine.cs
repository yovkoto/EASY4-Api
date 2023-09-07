
namespace Light.Easy.Dsl.Web.Messaging.StateMachines
{
    using System;
    using Automatonymous;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Dsl.Domain.Dtos.Responses;
    using Light.Easy.Dsl.Web.Messaging.Activities;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using MassTransit.Saga;
    using Microsoft.Extensions.Logging;

    public class DslStateMachine : MassTransitStateMachine<DslState>
    {
        private readonly ILogger<DslStateMachine> logger;

        public DslStateMachine(ILogger<DslStateMachine> logger)
        {
            this.logger = logger;
            this.InstanceState(x => x.CurrentState, this.Initialized, this.WaitForCustomerLogin);

            this.Event(() => this.LoginStartRequestEvent, x => x.CorrelateById(c => c.Message.Id).SelectId(c => c.Message.Id));
            this.Event(() => this.LoginCustomerResponseEvent, x => x.CorrelateBy(c => c.OrderId, x => x.Message.OrderId));

            this.Schedule(() => this.DslExpirationSchedule, instance => instance.ExpirationId, cfg =>
            {
                cfg.Delay = TimeSpan.FromMinutes(30); // TODO: Check the expiration delay
                cfg.Received = e => e.CorrelateById(c => c.Message.CorrelationId);
            });

            this.Initially(
                this.When(this.LoginStartRequestEvent)
                .IfElse(
                    x => x.Data.GetModel().Login.BrandType != Constants.BrandKeys.Dsl,
                    x => x.Then(x =>
                    {
                        this.logger.LogWarning("x.Data.model.Login.BrandType is not dsl so we finalize");
                    })
                    .Finalize(),
                    (x) => x.Schedule(this.DslExpirationSchedule, context => context.Init<DslStateTimeoutExpired>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<LoginCustomerActivity>())
                            .TransitionTo(this.Initialized)));

            this.During(
                this.Initialized,
                this.When(this.LoginStartRequestEvent) // TODO: make it a shared code as we use the same when we initialize the saga instance
                .IfElse(
                    x => x.Data.GetModel().Login.BrandType != Constants.BrandKeys.Dsl,
                    x => x.Then(x =>
                    {
                        this.logger.LogWarning("x.Data.model.Login.BrandType is not dsl so we finalize");
                    })
                    .Finalize(),
                    (x) => x.Schedule(this.DslExpirationSchedule, context => context.Init<DslStateTimeoutExpired>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<LoginCustomerActivity>())),
                this.When(this.LoginCustomerResponseEvent)
                    .Then(async x =>
                    {
                        this.logger.LogInformation("Login Customer response recieved");
                        x.Instance.CustomerLoginResponse = x.Data;

                        if (x.Instance.RequestDslCustomerLoginRequestId.HasValue)
                        {
                            var endpoint = await x.GetSendEndpoint(x.Instance.ResponseDslCustomerLoginAddress);
                            await endpoint.Send<ProcessDTO>(x.Data.Process, r => r.RequestId = x.Instance.RequestDslCustomerLoginRequestId);
                        }
                    }));

            this.DuringAny(
                this.When(this.DslExpirationSchedule.Received)
                .Then(x =>
                {
                    this.logger.LogWarning("Dsl State expired.");
                })
                .Finalize());

            this.SetCompletedWhenFinalized();
        }

        public State Initialized { get; private set; }

        public State WaitForCustomerLogin { get; private set; }

        public Event<OperationContextTyped<CustomerDTO>> LoginStartRequestEvent { get; private set; }

        public Event<LoginCustomerResponseDto> LoginCustomerResponseEvent { get; set; }

        public Schedule<DslState, DslStateTimeoutExpired> DslExpirationSchedule { get; private set; }
    }

    public class DslState : SagaStateMachineInstance, ISagaVersion
    {
        public Guid CorrelationId { get; set; } // its the ProcessId

        public Guid? ExpirationId { get; set; }

        public int Version { get; set; }

        public int CurrentState { get; set; }

        public string OrderId { get; set; }

        public LoginCustomerResponseDto CustomerLoginResponse { get; internal set; }

        public Guid? RequestDslCustomerLoginRequestId { get; internal set; }

        public Uri ResponseDslCustomerLoginAddress { get; internal set; }
    }

    public class DslStateTimeoutExpired
    {
        public Guid CorrelationId { get; set; }
    }
}
