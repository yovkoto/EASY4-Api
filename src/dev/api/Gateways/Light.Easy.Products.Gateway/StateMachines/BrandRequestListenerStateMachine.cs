namespace Light.Easy.Products.Gateway.StateMachines
{
    using Automatonymous;
    using MassTransit;
    using System;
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
            InstanceState(x => x.CurrentState, this.Created, this.Listening);

            Event(() => this.Notify, x => x.CorrelateById(m => m.Message.ListenerId));

            Event(() => this.RequestSended, x => x.CorrelateById(m => m.Message.BrandRequestListenerId));

            Event(() => this.RequestExpired, x => x.CorrelateById(m => m.Message.BrandRequestListenerId));

            Event(() => this.ResponseReceived, x => x.CorrelateById(m => m.Message.BrandRequestListenerId));

            Initially(
                When(this.Notify)
                    .Then(x => x.Instance.CorrelationId = x.Data.ListenerId)
                    .TransitionTo(this.Listening)
                );

            During(this.Listening,
                When(this.RequestSended)
                    .If(c => c.Instance.CorrelationId == c.Data.BrandRequestListenerId,
                        c => c
                        .PublishAsync(context =>
                        {
                            var scheduleId = Guid.NewGuid();

                            context.Instance.ScheduleRequests.Add((requestId: context.Data.BrandRequestId, scheduleId));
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
                        x.Instance.BrandResponses.Add((id: x.Data.BrandRequestId, isSucceeded: "Unsucceeded"));
                    }),

                When(this.ResponseReceived)
                    .If(c => !c.Instance.BrandResponses.Select(x => x.id).Contains(c.Data.BrandRequestId) &&
                             c.Instance.ScheduleRequests.Select(x => x.requestId).Contains(c.Data.BrandRequestId),
                        c => c
                        .PublishAsync(context => context.Init<IEndScheduleRequest>(new
                        {
                            ScheduleId = context.Instance.ScheduleRequests.FirstOrDefault(x => x.requestId == context.Data.BrandRequestId).ExpirationTokenId.Value,
                            context.Data.BrandRequestId,
                            context.Data.BrandRequestListenerId
                        }))
                        .Then(x =>
                        {
                            Console.WriteLine($"Success received: {x.Data.BrandRequestId} | {x.Data.IsSucceeded}");
                            x.Instance.BrandResponses.Add((id: x.Data.BrandRequestId, isSucceeded: x.Data.IsSucceeded));
                        }))
                );

            DuringAny(
                When(this.RequestExpired)
                    .If(c => c.Instance.BrandResponses.Count == 5,
                    c => c.Finalize()),

                When(this.ResponseReceived)
                    .If(c => c.Instance.BrandResponses.Count == 5,
                    c => c.Finalize())
                );

            SetCompletedWhenFinalized();
        }
    }
}
