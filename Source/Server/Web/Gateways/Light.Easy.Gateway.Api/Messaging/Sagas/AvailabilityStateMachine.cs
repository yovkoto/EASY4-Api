namespace Light.Easy.Gateway.Api.Messaging.Sagas
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Security;
    using Light.Easy.Gateway.Api.Messaging.Activity;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;

    public class AvailabilityState : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public int CurrentState { get; set; }

        public Guid? RequestId { get; set; }

        public Guid? ExpirationId { get; set; }

        public Guid OperationId { get; set; }

        public EasyPrincipal Principal { get; set; }

        public AvailabilityResponse Response { get; set; }
    }

    public class AvailabilityStateMachine : MassTransitStateMachine<AvailabilityState>
    {
        private readonly ILogger<AvailabilityStateMachine> logger;

        public AvailabilityStateMachine(
            ILogger<AvailabilityStateMachine> logger)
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
                    this.logger.LogDebug($"init: {x.Message.CorrelationId}");

                    x.Saga.CorrelationId = x.Message.CorrelationId;

                    // store the operation id from the context issued the request.
                    x.Saga.OperationId = x.Message.OperationId;
                })
                .IfElse(
                    x => { return false; },
                    x => x.Then(x =>
                    {
                        this.logger.LogDebug($"{nameof(this.RequestEvent)}: {x.Message.CorrelationId}");
                    }).Finalize(),
                    (x) =>
                    {
                        return x.Schedule(this.ExpirationSchedule, context => context.Init<AvailabilityTimeout>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<AvailabilityRequestActivity>())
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
                     (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<AvailabilityTimeout>(new { context.CorrelationId }))
                             .Activity(a => a.OfType<AvailabilityRequestActivity>()))
                             .TransitionTo(this.Running),
                 this.When(this.ResponseEvent)
                 .IfElse(
                     x => { return false; },
                     x => x.Then(x =>
                     {
                         this.logger.LogDebug($"{nameof(this.ResponseEvent)}: {x.Message.CorrelationId}");
                     }).Finalize(),
                     (x) =>
                         x.Schedule(this.ExpirationSchedule, context => context.Init<AvailabilityTimeout>(new { context.CorrelationId }))
                             .Activity(a => a.OfType<AvailabilityResponseActivity>())));

            this.During(
                this.Running,
                this.When(this.ResponseEvent)
                .If(
                    x => { return true; },
                    (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<AvailabilityTimeout>(new { context.CorrelationId }))
                        .Activity(a => a.OfType<AvailabilityResponseActivity>())));

            this.DuringAny(
                this.When(this.ExpirationSchedule.Received)
                    .Then(x =>
                    {
                        this.logger.LogDebug($"{nameof(this.ExpirationSchedule)}: {x.Message.CorrelationId}");

                        // todo: (sm 2023-10-16) mark expiration and notify UI if needed.
                    })
                    .Finalize(),
                this.When(this.DoneEvent)
                    .If(
                        x =>
                        {
                            this.logger.LogDebug($"{nameof(this.DoneEvent)}: {x.Message.CorrelationId}");

                            return true;
                        },
                        (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<AvailabilityTimeout>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<AvailabilityFinalizeActivity>()))
                            .Finalize());

            this.SetCompletedWhenFinalized();
        }

        public State Initialized { get; private set; }

        public State Running { get; private set; }

        public State Done { get; private set; }

        public Event<AvailabilityRequest> RequestEvent { get; private set; }

        public Event<AvailabilityBrand> ResponseEvent { get; private set; }

        public Event<AvailabilityResponse> DoneEvent { get; private set; }

        public Schedule<AvailabilityState, AvailabilityTimeout> ExpirationSchedule { get; private set; }

        private AvailabilityResponse AvailabilityFinal { get; set; }
    }

    public class AvailabilityTimeout
    {
        public Guid CorrelationId { get; set; }
    }
}
