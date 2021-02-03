namespace Light.Easy.Domain.Messaging.State.Listener
{
    using Automatonymous;
    using Automatonymous.Binders;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.State.Brand;
    using MassTransit;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    //public class RequestListenerStateMachine :
    //    MassTransitStateMachine<RequestListener>
    //{
    //    public State Created { get; }

    //    public State Listening { get; }

    //    public Event<INotifyListener> Notify { get; }

    //    public Event<IRequestSended> RequestSended { get; }

    //    public Event<IResponseReceived> ResponseReceived { get; }

    //    public Event<IExipireRequestInListener> RequestExpired { get; }

    //    public RequestListenerStateMachine()
    //    {
    //        InstanceState(x => x.CurrentState, Created, Listening);

    //        Event(() => this.Notify, x => x.CorrelateById(m => m.Message.ListenerId));
    //        Event(() => this.RequestSended, x => x.CorrelateById(m => m.Message.RequestListenerId));
    //        Event(() => this.RequestExpired, x => x.CorrelateById(m => m.Message.RequestListenerId));
    //        Event(() => this.ResponseReceived, x => x.CorrelateById(m => m.Message.RequestListenerId));

    //        Initially(
    //            When(this.Notify)
    //                .Then(x =>
    //                {
    //                    x.Instance.CorrelationId = x.Data.ListenerId;
    //                    x.Instance.Responses = new List<(Guid Id, BrandDTO Brand)>();
    //                    x.Instance.ScheduleRequests = new List<(Guid requestId, Guid? ExpirationTokenId)>();
    //                })
    //                .TransitionTo(this.Listening)
    //            );

    //        During(this.Listening,
    //            When(this.RequestSended)
    //                .If(c => c.Instance.CorrelationId == c.Data.RequestListenerId,
    //                    c => c
    //                    .PublishAsync(context =>
    //                    {
    //                        var scheduleId = Guid.NewGuid();

    //                        context.Instance.ScheduleRequests.Add((RequestId: context.Data.RequestId, scheduleId));

    //                        Console.WriteLine("Start schedule: " + context.Data.RequestId + Environment.NewLine);

    //                        return context.Init<IStartScheduleRequest>(new
    //                        {
    //                            ScheduleId = scheduleId,
    //                            context.Data.RequestId,
    //                            context.Data.RequestListenerId
    //                        });
    //                    })
    //                    ),

    //            When(this.RequestExpired)
    //                .Then(x =>
    //                {
    //                    x.Instance.Responses.Add((Id: x.Data.RequestId, Brand: default));
    //                }),

    //            When(this.ResponseReceived)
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
    //                        Console.WriteLine($"Success received: {x.Data.RequestId} | {x.Data.Brand.Products.Count}");
    //                        x.Instance.BrandResponses.Add((Id: x.Data.RequestId, x.Data.Brand));
    //                    }))
    //            );

    //        DuringAny(
    //            When(this.RequestExpired)
    //                .CheckForFinalize(),

    //            When(this.ResponseReceived)
    //                .CheckForFinalize()
    //            );

    //        SetCompletedWhenFinalized();
    //    }
    //}

    //public static class BrandRequestListenerExtensions
    //{
    //    public static EventActivityBinder<RequestListener, TData> CheckForFinalize<TData>(this EventActivityBinder<RequestListener, TData> binder)
    //        where TData : class, IBrand
    //        => binder.If(condition =>
    //            {
    //                return condition.Instance.BrandResponses.Count == 3;
    //            },
    //            callback => callback.Then(context =>
    //            {
    //                var serObj = JsonConvert.SerializeObject(context.Instance.BrandResponses.Select(x => new { BrandId = x.Id, x.Brand }), Formatting.Indented);
    //                Console.WriteLine(serObj);
    //            })
    //            .Finalize());
    //}
}
