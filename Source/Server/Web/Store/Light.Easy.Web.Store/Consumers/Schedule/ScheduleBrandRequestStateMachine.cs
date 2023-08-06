namespace Light.Easy.Web.Store.Consumers.Schedule
{
    using System;
    using Automatonymous;
    using Light.Easy.Domain.Messaging.Abstractions;
    using MassTransit;

    public class ScheduleBrandRequestStateMachine :
        MassTransitStateMachine<ScheduleBrandRequest>
    {
        public State Scheduling { get; }

        public Event<IStartScheduleRequest> StartScheduling { get; }

        public Event<IEndScheduleRequest> EndScheduling { get; }

        public Event<IRequestExpired> RequestExpired { get; }

        public Schedule<ScheduleBrandRequest, IRequestExpired> BrandRequestExpired { get; }

        public ScheduleBrandRequestStateMachine()
        {
            this.InstanceState(x => x.CurrentState, this.Scheduling);

            this.Event(() => this.StartScheduling, x => x.CorrelateById(m => m.Message.ScheduleId));

            this.Event(() => this.EndScheduling, x => x.CorrelateById(m => m.Message.ScheduleId));

            this.Event(() => this.RequestExpired, x => x.CorrelateById(m => m.Message.ScheduleId));

            this.Schedule(() => this.BrandRequestExpired, x => x.ExpirationTokenId, x => x.Delay = TimeSpan.FromSeconds(5));

            this.Initially(
                this.When(this.StartScheduling)
                    .Then(x =>
                    {
                        x.Instance.CorrelationId = x.Data.ScheduleId;
                        x.Instance.RequestId = x.Data.RequestId;
                        x.Instance.RequestListenerId = x.Data.RequestListenerId;
                    })
                    .Schedule(
                        this.BrandRequestExpired,
                            context => context.Init<IRequestExpired>(new
                            {
                                ScheduleId = context.Instance.CorrelationId,
                                context.Data.RequestId,
                                context.Data.RequestListenerId
                            }))
                    .TransitionTo(this.Scheduling));

            this.During(
                this.Scheduling,
                this.When(this.RequestExpired)
                    .PublishAsync(x => x.Init<IExipireRequestInListener>(new
                    {
                        ScheduleId = x.Instance.CorrelationId,
                        x.Data.RequestId,
                        x.Data.RequestListenerId
                    }))
                    .Finalize(),

                this.When(this.EndScheduling)
                    .Finalize());

            this.SetCompletedWhenFinalized();
        }
    }
}
