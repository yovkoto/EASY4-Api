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
    using Light.Easy.Domain.Common.Extensions;
    using System.Threading.Tasks;

    public class PortfolioState : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public string Dummy { get; set; }

        public int CurrentState { get; set; }

        public Guid? RequestId { get; set; }

        public Guid? ExpirationId { get; set; }

        public string Token { get; set; }

        public OperationReaction Reaction { get; set; }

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
                    x.Instance.Dummy = x.Data.CorrelationId.ToString();
                    x.Instance.Reaction = x.Data.Reaction;
                })
                .IfElse(
                    x => { return false; },
                    x => x.Then(x =>
                    {
                        this.logger.LogDebug($"{nameof(this.RequestEvent)}: {x.Data.CorrelationId}");
                    }).Finalize(),
                    (x) =>
                    {
                        return x.Schedule(this.ExpirationSchedule, context => context.Init<PortfolioTimeout>(new { context.Instance.CorrelationId }))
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
                        (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<PortfolioTimeout>(new { context.Instance.CorrelationId }))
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
                            x.Schedule(this.ExpirationSchedule, context => context.Init<PortfolioTimeout>(new { context.Instance.CorrelationId }))
                                .Activity(a => a.OfType<PortfolioResponseActivity>())));

            this.During(
                this.Running,
                this.When(this.ResponseEvent)
                .If(
                    x => { return true; },
                    (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<PortfolioTimeout>(new { context.Instance.CorrelationId }))
                        .Activity(a => a.OfType<PortfolioResponseActivity>())));

            this.DuringAny(
                this.When(this.ExpirationSchedule.Received)
                    .Then(x =>
                    {
                        this.logger.LogDebug($"{nameof(this.ExpirationSchedule)}: {x.Data.CorrelationId}");
                    })
                    .Finalize(),
                this.When(this.DoneEvent)
                    .Activity(a => a.OfType<PortfolioFinalizeActivity>())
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
    }

    public class PortfolioTimeout : StateMachineTimeout { }
}