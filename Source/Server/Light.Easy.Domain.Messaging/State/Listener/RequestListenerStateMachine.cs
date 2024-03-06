namespace Light.Easy.Domain.Messaging.State.Listener
{
    // public class RequestListenerStateMachine :
    //    MassTransitStateMachine<RequestListener>
    // {
    //    public State Created { get; }

    // public State Listening { get; }

    // public Event<INotifyListener> Notify { get; }

    // public Event<IRequestSended> RequestSended { get; }

    // public Event<IResponseReceived> ResponseReceived { get; }

    // public Event<IExipireRequestInListener> RequestExpired { get; }

    // public RequestListenerStateMachine()
    //    {
    //        InstanceState(x => x.CurrentState, Created, Listening);

    // Event(() => this.Notify, x => x.CorrelateById(m => m.Message.ListenerId));
    //        Event(() => this.RequestSended, x => x.CorrelateById(m => m.Message.RequestListenerId));
    //        Event(() => this.RequestExpired, x => x.CorrelateById(m => m.Message.RequestListenerId));
    //        Event(() => this.ResponseReceived, x => x.CorrelateById(m => m.Message.RequestListenerId));

    // Initially(
    //            When(this.Notify)
    //                .Then(x =>
    //                {
    //                    x.Saga.CorrelationId = x.Message.ListenerId;
    //                    x.Saga.Responses = new List<(Guid Id, BrandDTO Brand)>();
    //                    x.Saga.ScheduleRequests = new List<(Guid requestId, Guid? ExpirationTokenId)>();
    //                })
    //                .TransitionTo(this.Listening)
    //            );

    // During(this.Listening,
    //            When(this.RequestSended)
    //                .If(c => c.Instance.CorrelationId == c.Data.RequestListenerId,
    //                    c => c
    //                    .PublishAsync(context =>
    //                    {
    //                        var scheduleId = Guid.NewGuid();

    // context.Instance.ScheduleRequests.Add((RequestId: context.Data.RequestId, scheduleId));

    // return context.Init<IStartScheduleRequest>(new
    //                        {
    //                            ScheduleId = scheduleId,
    //                            context.Data.RequestId,
    //                            context.Data.RequestListenerId
    //                        });
    //                    })
    //                    ),

    // When(this.RequestExpired)
    //                .Then(x =>
    //                {
    //                    x.Saga.Responses.Add((Id: x.Message.RequestId, Brand: default));
    //                }),

    // When(this.ResponseReceived)
    //                .If(c => !c.Instance.Responses.Select(x => x.Id).Contains(c.Data.RequestId) &&
    //                         c.Instance.ScheduleRequests.Select(x => x.RequestId).Contains(c.Data.RequestId),
    //                    c => c
    //                    .PublishAsync(context => context.Init<IEndScheduleRequest>(new
    //                    {
    //                        ScheduleId = context.Instance.ScheduleRequests.FirstOrDefault(x => x.RequestId == context.Data.RequestId).ExpirationTokenId.Value,
    //                        context.Data.RequestId,
    //                        context.Data.RequestListenerId
    //                    }))
    //                    .Then(x =>
    //                    {

    // x.Saga.BrandResponses.Add((Id: x.Message.RequestId, x.Message.Brand));
    //                    }))
    //            );

    // DuringAny(
    //            When(this.RequestExpired)
    //                .CheckForFinalize(),

    // When(this.ResponseReceived)
    //                .CheckForFinalize()
    //            );

    // SetCompletedWhenFinalized();
    //    }
    // }

    // public static class BrandRequestListenerExtensions
    // {
    //    public static EventActivityBinder<RequestListener, TData> CheckForFinalize<TData>(this EventActivityBinder<RequestListener, TData> binder)
    //        where TData : class, IBrand
    //        => binder.If(condition =>
    //            {
    //                return condition.Instance.BrandResponses.Count == 3;
    //            },
    //            callback => callback.Then(context =>
    //            {
    //                var serObj = JsonConvert.SerializeObject(context.Instance.BrandResponses.Select(x => new { BrandId = x.Id, x.Brand }), Formatting.Indented);
    //            })
    //            .Finalize());
    // }
}
