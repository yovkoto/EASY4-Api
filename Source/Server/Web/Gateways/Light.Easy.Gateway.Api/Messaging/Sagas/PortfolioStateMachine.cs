namespace Light.Easy.Gateway.Api.Messaging.Sagas
{
    using System;
    using Automatonymous;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Messaging.State;
    using Light.Easy.Domain.Security;
    using Light.Easy.Gateway.Api.Messaging.Activity;
    using MassTransit;
    using MassTransit.Saga;
    using Microsoft.Extensions.Logging;

    public class PortfolioState : SagaStateMachineInstance, ISagaVersion
        {
            public int Version { get; set; }

            public Guid CorrelationId { get; set; }

            public int CurrentState { get; set; }

            public Guid? RequestId { get; set; }

            public Guid? ExpirationId { get; set; }

            public string Token { get; set; }

            //public PortfolioRequest Request { get; set; }

            public PortfolioResponse Response { get; set; }
        }

    public class PortfolioStateMachine : MassTransitStateMachine<PortfolioState>
    {
        private readonly ILogger<PortfolioStateMachine> logger;

        public PortfolioStateMachine(ILogger<PortfolioStateMachine> logger)
        {
            this.logger = logger;

            this.InstanceState(x => x.CurrentState);

            this.Event(() => this.RequestEvent, x => x.CorrelateById(context => context.Message.CorrelationId));

            this.Event(() => this.ResponseEvent, x => x.CorrelateById(context => context.Message.CorrelationId));

            this.Event(() => this.DoneEvent, x => x.CorrelateById(context => context.Message.CorrelationId));

            this.Schedule(() => this.ExpirationSchedule, instance => instance.ExpirationId, cfg =>
            {
                cfg.Delay = TimeSpan.FromMinutes(Defaults.EposRequestTimeout);

                cfg.Received = e => e.CorrelateById(c => c.Message.CorrelationId);
            });

            this.Initially(
                this.When(this.RequestEvent)
                .Then(x =>
                {
                    this.logger.LogDebug($"init: {x.Data.CorrelationId}");

                    x.Instance.CorrelationId = x.Data.CorrelationId;

                    x.Instance.Token = x.Data.Token;
                })
                .IfElse(
                    x => { return false; },
                    x => x.Then(x =>
                    {
                        this.logger.LogDebug($"{nameof(this.RequestEvent)}: {x.Data.CorrelationId}");
                    }).Finalize(),
                    (x) =>
                    {
                        return x.Schedule(this.ExpirationSchedule, context => context.Init<PortfolioTimeout>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<PortfolioRequestActivity>())
                            .TransitionTo(this.Initialized);
                    }));

            this.During(
                    this.Initialized,
                    this.When(this.RequestEvent)
                    .IfElse(
                        x => { return false; },
                        x => x.Then(x =>
                        {
                            this.logger.LogDebug(Defaults.WarningLogMissing);
                        }).Finalize(),
                        (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<PortfolioTimeout>(new { context.CorrelationId }))
                                .Activity(a => a.OfType<PortfolioRequestActivity>()))
                                .TransitionTo(this.Running),
                    this.When(this.ResponseEvent)
                    .IfElse(
                        x => { return false; },
                        x => x.Then(x =>
                        {
                            this.logger.LogDebug($"{nameof(this.ResponseEvent)}: {x.Data.CorrelationId}");
                        }).Finalize(),
                        (x) =>
                            x.Schedule(this.ExpirationSchedule, context => context.Init<PortfolioTimeout>(new { context.CorrelationId }))
                                .Activity(a => a.OfType<PortfolioResponseActivity>())));

            this.During(
                this.Running,
                this.When(this.ResponseEvent)
                .If(
                    x => { return true; },
                    (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<PortfolioTimeout>(new { context.CorrelationId }))
                        .Activity(a => a.OfType<PortfolioResponseActivity>())));

            this.DuringAny(
                this.When(this.ExpirationSchedule.Received)
                    .Then(x =>
                    {
                        this.logger.LogDebug($"{nameof(this.ExpirationSchedule)}: {x.Data.CorrelationId}");

                    // todo: (sm 2023-10-16) mark expiration and notify UI if needed.
                })
                    .Finalize(),
                this.When(this.DoneEvent)
                    .If(
                        x =>
                        {
                            this.logger.LogDebug($"{nameof(this.DoneEvent)}: {x.Data.CorrelationId}");

                            return true;
                        },
                        (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<PortfolioTimeout>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<PortfolioFinalizeActivity>()))
                            .Finalize());

            this.SetCompletedWhenFinalized();
        }

        public State Initialized { get; private set; }

        public State Running { get; private set; }

        public State Done { get; private set; }

        public Event<PortfolioRequest> RequestEvent { get; private set; }

        public Event<PortfolioBrand> ResponseEvent { get; private set; }

        public Event<PortfolioResponse> DoneEvent { get; private set; }

        public Schedule<PortfolioState, PortfolioTimeout> ExpirationSchedule { get; private set; }

        private PortfolioResponse PortfolioFinal { get; set; }
    }

    public class PortfolioTimeout : StateMachineTimeout { }

}