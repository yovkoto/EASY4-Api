namespace Light.Easy.Web.Store.Consumers.Schedule
{
    using Light.Easy.Domain.Messaging.Abstractions;
    using MassTransit;
    using System;

    public class ScheduleBrandRequestStateMachine : MassTransitStateMachine<ScheduleBrandRequestState>
    {
        public ScheduleBrandRequestStateMachine()
        {
            this.InstanceState(x => x.CurrentState, this.Scheduling);

            this.Event(() => this.StartScheduling, x => x.CorrelateById(m => m.Message.ScheduleId));

            this.Event(() => this.EndScheduling, x => x.CorrelateById(m => m.Message.ScheduleId));

            this.Schedule(() => this.BrandRequestExpired, saga => saga.ExpirationTokenId, s =>
            {
                s.Delay = TimeSpan.FromMilliseconds(Domain.Messaging.Defaults.TimeoutSaga);
                s.Received = r => r.CorrelateById(context => context.Message.CorrelationId);
            });

            this.Initially(
                this.When(this.StartScheduling)
                    .Then(x =>
                    {
                        x.Saga.CorrelationId = x.Message.ScheduleId;
                        x.Saga.RequestId = x.Message.RequestId;
                        x.Saga.RequestListenerId = x.Message.RequestListenerId;
                    })
                    .Schedule(
                        this.BrandRequestExpired,
                        context => context.Init<IRequestExpired>(new
                        {
                            CorrelationId = context.Saga.CorrelationId,
                        }))
                    .TransitionTo(this.Scheduling));

            this.During(
                this.Scheduling,
                this.When(this.BrandRequestExpired.Received)
                    .PublishAsync(x => x.Init<IExipireRequestInListener>(new
                    {
                        ScheduleId = x.Saga.CorrelationId,
                        RequestId = x.Saga.RequestId,
                        RequestListenerId = x.Saga.RequestListenerId
                    }))
                    .Finalize(),
                this.When(this.EndScheduling).Finalize());

            this.SetCompletedWhenFinalized();
        }

        public State Scheduling { get; }

        public Event<IStartScheduleRequest> StartScheduling { get; }

        public Event<IEndScheduleRequest> EndScheduling { get; }

        public Schedule<ScheduleBrandRequestState, IRequestExpired> BrandRequestExpired { get; }
    }
}
