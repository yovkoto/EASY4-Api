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
    using Light.Easy.Domain.Messaging.Tools;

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

                    x.Instance.RequestId = x.Data.CorrelationId;

                    x.Instance.CorrelationId = x.Data.CorrelationId = Guid.NewGuid();

                    x.Instance.Token = x.Data.Token;
                    x.Instance.Dummy = x.Instance.CorrelationId.ToString();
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
                        .Activity(a => a.OfType<PortfolioRequestActivity>()));

            this.DuringAny(
                this.When(this.ResponseEvent)
                    .Activity(a => a.OfType<PortfolioResponseActivity>())
                    .If(
                        x => { return x.Instance.Response.IsDone; },
                        x => x.Then(async x =>
                        {
                            this.logger.LogDebug($"{nameof(this.ResponseEvent)}: done {x.Data.CorrelationId}");

                            // publish response immediatelly since it wont work in the reaction itself.
                            if (x.Instance.Reaction.Type == EOperationResponse.BusResponse)
                            {
                                var endpoint = await x.GetSendEndpoint(x.Instance.Reaction.Address);

                                await endpoint.Send<PortfolioResponse>(
                                    x.Instance.Response,
                                    r =>
                                    {
                                        r.RequestId = x.Instance.RequestId;
                                        r.SetAuth(x.Instance.Token);
                                    });

                                // raise the event manually.
                                // await this.RaiseEvent(x.Instance, this.DoneEvent, x.Instance.Response);
                                // raise the event manually.
                                // await x.Publish(x.Instance.Response);
                            }
                        })),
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

        public State Done { get; private set; }

        public Event<PortfolioRequest> RequestEvent { get; private set; }

        public Event<PortfolioBrand> ResponseEvent { get; private set; }

        public Event<PortfolioResponse> DoneEvent { get; private set; }

        public Schedule<PortfolioState, PortfolioTimeout> ExpirationSchedule { get; private set; }
    }

    public class PortfolioTimeout : StateMachineTimeout { }
}