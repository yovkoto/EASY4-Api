namespace Light.Easy.Epos.Web.Messaging.Sagas
{
    using System;
    using Automatonymous;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Model;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class EposStateMachine : MassTransitStateMachine<EposState>
    {
        private readonly ILogger<EposStateMachine> logger;

        public EposStateMachine(ILogger<EposStateMachine> logger)
        {
            this.logger = logger;

            this.InstanceState(x => x.CurrentState, this.Initialized, this.Running, this.Done);

            this.Event(() => this.RequestEvent, x => x.CorrelateById(c => c.Message.OperationId).SelectId(c => c.Message.OperationId));

            this.Event(() => this.ResponseEvent, x => x.CorrelateBy(c => c.TaskId, x => x.Message.TaskId));

            this.Event(() => this.DoneEvent, x => x.CorrelateBy(c => c.TaskId, x => x.Message.TaskId));

            this.Schedule(() => this.ExpirationSchedule, instance => instance.ExpirationId, cfg =>
            {
                cfg.Delay = TimeSpan.FromMinutes(Defaults.EposRequestTimeout);

                cfg.Received = e => e.CorrelateById(c => c.Message.CorrelationId);
            });

            this.Initially(
                this.When(this.RequestEvent)
                .Then(x => {
                    x.Instance.TaskId = x.Data.TaskId;
                })
                .IfElse(
                    x => { return false; }, // dummy check
                    x => x.Then(x =>
                    {
                        this.logger.LogWarning("usefull information");
                    }).Finalize(),
                    (x) =>
                    {
                        return x.Schedule(this.ExpirationSchedule, context => context.Init<EposTimeout>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<EposRequestActivity>())
                            .TransitionTo(this.Initialized);
                    }));

            this.During(
                this.Initialized,
                this.When(this.RequestEvent)
                .IfElse(
                    x => { return false; }, // dummy check
                    x => x.Then(x =>
                    {
                        this.logger.LogWarning("usefull information");
                    }).Finalize(),
                    (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<EposTimeout>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<EposRequestActivity>()))
                            .TransitionTo(this.Running),
                this.When(this.ResponseEvent)
                .IfElse(
                    x => { return false; }, // dummy check
                    x => x.Then(x =>
                    {
                        this.logger.LogWarning("usefull information");
                    }).Finalize(),
                    (x) =>
                        x.Schedule(this.ExpirationSchedule, context => context.Init<EposTimeout>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<EposResponseActivity>())
                    )
                );

            this.During(
                this.Running,
                this.When(this.ResponseEvent)
                .If(
                    x => { return true; },
                    (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<EposTimeout>(new { context.CorrelationId }))
                        .Activity(a => a.OfType<EposResponseActivity>()))
                );

            this.DuringAny(
                this.When(this.ExpirationSchedule.Received)
                    .Then(x =>
                    {
                        this.logger.LogWarning("epos saga expired " + x.Data.CorrelationId);

                        // todo: (sm 2023-10-16) mark expiration and notify UI if needed.
                    })
                    .Finalize(),
                this.When(this.DoneEvent)
                    .If(
                        x => { return true; },
                        (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<EposTimeout>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<EposFinalizeActivity>()))
                            .Finalize()
                );

            this.SetCompletedWhenFinalized();
        }

        public Event<EposRequestItem> RequestEvent { get; private set; }

        public Event<EposResponseItem> ResponseEvent { get; set; }

        public Event<EposDoneItem> DoneEvent { get; set; }

        public Schedule<EposState, EposTimeout> ExpirationSchedule { get; private set; }

        public State Initialized { get; private set; }

        public State Running { get; private set; }

        public State Done { get; private set; }

        public Schedule<EposState, IExpiredEpos> CompletionTimeout { get; private set; }
    }

    public interface IExpiredEpos
    {
        Guid CorrelationId { get; }
    }
}
