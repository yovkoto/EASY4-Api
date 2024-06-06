namespace Light.Easy.Web.Store.Consumers.Listener
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Requests.Brand;
    using MassTransit;
    using Newtonsoft.Json;

    public static class BrandRequestListenerExtensions
    {
        public static EventActivityBinder<BrandRequestListener, TData> CheckForFinalize<TData>(this EventActivityBinder<BrandRequestListener, TData> binder)
            where TData : class, IBrand
            => binder.If(
                condition =>
                {
                    return condition.Saga.BrandResponses.Count == 3;
                },
                callback => callback.Then(context =>
                {
                    var serObj = JsonConvert.SerializeObject(context.Saga.BrandResponses.Select(x => new { BrandId = x.Id, x.Brand }), Formatting.Indented);
                })
                .Finalize());
    }

    public class BrandRequestListenerStateMachine :
        MassTransitStateMachine<BrandRequestListener>
    {
        public BrandRequestListenerStateMachine()
        {
            this.InstanceState(x => x.CurrentState, this.Created, this.Listening);

            this.Event(() => this.Notify, x => x.CorrelateById(m => m.Message.ListenerId));

            this.Event(() => this.RequestSended, x => x.CorrelateById(m => m.Message.BrandRequestListenerId));

            this.Event(() => this.RequestExpired, x => x.CorrelateById(m => m.Message.BrandRequestListenerId));

            this.Event(() => this.ResponseReceived, x => x.CorrelateById(m => m.Message.BrandRequestListenerId));

            this.Initially(
                this.When(this.Notify)
                    .Then(x =>
                    {
                        x.Saga.CorrelationId = x.Message.ListenerId;
                        x.Saga.BrandResponses = new List<(Guid Id, BrandDTO Brand)>();
                        x.Saga.ScheduleRequests = new List<(Guid requestId, Guid? ExpirationTokenId)>();
                    })
                    .TransitionTo(this.Listening));

            this.During(
                this.Listening,
                this.When(this.RequestSended)
                    .If(
                        c => c.Saga.CorrelationId == c.Message.BrandRequestListenerId,
                        c => c
                        .PublishAsync(context =>
                        {
                            var scheduleId = Guid.NewGuid();

                            context.Saga.ScheduleRequests.Add((RequestId: context.Message.BrandRequestId, scheduleId));

                            return context.Init<IStartScheduleRequest>(new
                            {
                                ScheduleId = scheduleId,
                                context.Message.BrandRequestId,
                                context.Message.BrandRequestListenerId
                            });
                        })),
                this.When(this.RequestExpired)
                    .Then(x =>
                    {
                        x.Saga.BrandResponses.Add((Id: x.Message.BrandRequestId, Brand: default));
                    }),
                this.When(this.ResponseReceived)
                    .If(
                        c => !c.Saga.BrandResponses.Select(x => x.Id).Contains(c.Message.BrandRequestId) &&
                             c.Saga.ScheduleRequests.Select(x => x.RequestId).Contains(c.Message.BrandRequestId),
                        c => c
                        .PublishAsync(context => context.Init<IEndScheduleRequest>(new
                        {
                            ScheduleId = context.Saga.ScheduleRequests.FirstOrDefault(x => x.RequestId == context.Message.BrandRequestId).ExpirationTokenId.Value,
                            context.Message.BrandRequestId,
                            context.Message.BrandRequestListenerId
                        }))
                        .Then(x =>
                        {
                            x.Saga.BrandResponses.Add((Id: x.Message.BrandRequestId, x.Message.Brand));
                        })));

            this.DuringAny(
                this.When(this.RequestExpired)
                    .CheckForFinalize(),
                this.When(this.ResponseReceived)
                    .CheckForFinalize());

            this.SetCompletedWhenFinalized();
        }

        public State Created { get; }

        public State Listening { get; }

        public Event<INotifyListener> Notify { get; }

        public Event<IBrandRequestSended> RequestSended { get; }

        public Event<IBrandResponseReceived> ResponseReceived { get; }

        public Event<IExipireBrandRequestInListener> RequestExpired { get; }
    }
}
