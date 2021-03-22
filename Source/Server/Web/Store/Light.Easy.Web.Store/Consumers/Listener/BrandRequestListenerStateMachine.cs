namespace Light.Easy.Web.Store.Consumers.Listener
{
    using Automatonymous;
    using Automatonymous.Binders;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Requests.Brand;
    using Light.Easy.Web.Store.Consumers.Schedule;
    using MassTransit;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class BrandRequestListenerStateMachine :
        MassTransitStateMachine<BrandRequestListener>
    {
        public State Created { get; }

        public State Listening { get; }

        public Event<INotifyListener> Notify { get; }

        public Event<IBrandRequestSended> RequestSended { get; }

        public Event<IBrandResponseReceived> ResponseReceived { get; }

        public Event<IExipireBrandRequestInListener> RequestExpired { get; }

        public BrandRequestListenerStateMachine()
        {
            InstanceState(x => x.CurrentState, Created, Listening);

            Event(() => this.Notify, x => x.CorrelateById(m => m.Message.ListenerId));

            Event(() => this.RequestSended, x => x.CorrelateById(m => m.Message.BrandRequestListenerId));

            Event(() => this.RequestExpired, x => x.CorrelateById(m => m.Message.BrandRequestListenerId));

            Event(() => this.ResponseReceived, x => x.CorrelateById(m => m.Message.BrandRequestListenerId));

            Initially(
                When(this.Notify)
                    .Then(x =>
                    {
                        x.Instance.CorrelationId = x.Data.ListenerId;
                        x.Instance.BrandResponses = new List<(Guid Id, BrandDTO Brand)>();
                        x.Instance.ScheduleRequests = new List<(Guid requestId, Guid? ExpirationTokenId)>();
                    })
                    .TransitionTo(this.Listening)
                );

            During(this.Listening,
                When(this.RequestSended)
                    .If(c => c.Instance.CorrelationId == c.Data.BrandRequestListenerId,
                        c => c
                        .PublishAsync(context =>
                        {
                            var scheduleId = Guid.NewGuid();

                            context.Instance.ScheduleRequests.Add((RequestId: context.Data.BrandRequestId, scheduleId));

                            Console.WriteLine("Start schedule: " + context.Data.BrandRequestId + Environment.NewLine);

                            return context.Init<IStartScheduleRequest>(new
                            {
                                ScheduleId = scheduleId,
                                context.Data.BrandRequestId,
                                context.Data.BrandRequestListenerId
                            });
                        })
                        ),

                When(this.RequestExpired)
                    .Then(x =>
                    {
                        x.Instance.BrandResponses.Add((Id: x.Data.BrandRequestId, Brand: default));
                    }),

                When(this.ResponseReceived)
                    .If(c => !c.Instance.BrandResponses.Select(x => x.Id).Contains(c.Data.BrandRequestId) &&
                             c.Instance.ScheduleRequests.Select(x => x.RequestId).Contains(c.Data.BrandRequestId),
                        c => c
                        .PublishAsync(context => context.Init<IEndScheduleRequest>(new
                        {
                            ScheduleId = context.Instance.ScheduleRequests.FirstOrDefault(x => x.RequestId == context.Data.BrandRequestId).ExpirationTokenId.Value,
                            context.Data.BrandRequestId,
                            context.Data.BrandRequestListenerId
                        }))
                        .Then(x =>
                        {
                            Console.WriteLine($"Success received: {x.Data.BrandRequestId} | {x.Data.Brand.products.Count}");
                            x.Instance.BrandResponses.Add((Id: x.Data.BrandRequestId, x.Data.Brand));
                        }))
                );

            DuringAny(
                When(this.RequestExpired)
                    .CheckForFinalize(),

                When(this.ResponseReceived)
                    .CheckForFinalize()
                );

            SetCompletedWhenFinalized();
        }
    }

    public static class BrandRequestListenerExtensions
    {
        public static EventActivityBinder<BrandRequestListener, TData> CheckForFinalize<TData>(this EventActivityBinder<BrandRequestListener, TData> binder)
            where TData : class, IBrand
            => binder.If(condition =>
                {
                    return condition.Instance.BrandResponses.Count == 3;
                },
                callback => callback.Then(context =>
                {
                    var serObj = JsonConvert.SerializeObject(context.Instance.BrandResponses.Select(x => new { BrandId = x.Id, x.Brand }), Formatting.Indented);
                    
                    Console.WriteLine(serObj);
                })
                .Finalize());
    }
}
