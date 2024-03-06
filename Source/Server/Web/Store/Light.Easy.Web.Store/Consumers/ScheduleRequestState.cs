namespace Light.Easy.Web.Store.Consumers.Schedule
{
    // public class ScheduleRequestState : // TODO check do you need to rename
    //    MassTransitStateMachine<ScheduleRequest>
    // {
    //    public State Scheduling { get; }

    // public Event<IStartScheduleRequest> StartScheduling { get; }

    // public Event<IEndScheduleRequest> EndScheduling { get; }

    // public Event<IRequestExpired> RequestExpired { get; }

    // public Schedule<ScheduleRequest, IRequestExpired> BrandRequestExpired { get; }

    // public ScheduleRequestState()
    //    {
    //        InstanceState(x => x.CurrentState, this.Scheduling);

    // Event(() => this.StartScheduling, x => x.CorrelateById(m => m.Message.ScheduleId));

    // Event(() => this.EndScheduling, x => x.CorrelateById(m => m.Message.ScheduleId));

    // Event(() => this.RequestExpired, x => x.CorrelateById(m => m.Message.ScheduleId));

    // Schedule(() => this.BrandRequestExpired, x => x.ExpirationTokenId, x => x.Delay = TimeSpan.FromSeconds(5));

    // Initially(
    //            When(this.StartScheduling)
    //                .Then(x =>
    //                {
    //                    x.Saga.CorrelationId = x.Message.ScheduleId;
    //                    x.Saga.RequestId = x.Message.RequestId;
    //                    x.Saga.RequestListenerId = x.Message.RequestListenerId;
    //                })
    //                .Schedule(this.BrandRequestExpired,
    //                        context => context.Init<IRequestExpired>(new
    //                        {
    //                            ScheduleId = context.Saga.CorrelationId,
    //                            context.Message.RequestId,
    //                            context.Message.RequestListenerId
    //                        }))
    //                .TransitionTo(this.Scheduling)
    //            );

    // During(this.Scheduling,
    //            When(this.RequestExpired)
    //                .PublishAsync(x => x.Init<IExipireRequestInListener>(new
    //                {
    //                    ScheduleId = x.Saga.CorrelationId,
    //                    x.Message.RequestId,
    //                    x.Message.RequestListenerId
    //                }))
    //                .Finalize(),

    // When(this.EndScheduling)
    //                .Finalize());

    // SetCompletedWhenFinalized();
    //    }
    // }
}
