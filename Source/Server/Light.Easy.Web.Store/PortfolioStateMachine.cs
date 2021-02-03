using Automatonymous;
using Light.Easy.Domain.Messaging;
using Light.Easy.Domain.Messaging.Abstractions;
using Light.Easy.Domain.Messaging.State;
using Light.Easy.Web.Store.Consumers.Schedule;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Light.Easy.Web.Store
{
    public class PortfolioListener : MassTransitStateMachine<RequestListener>
    {
        public State Created { get; }

        public State Listening { get; }

        public Event<INotifyListener> Notify { get; }

        public Event<IRequestSended> RequestSended { get; }

        public Event<IResponseReceived> ResponseReceived { get; }

        public Event<IStateRequestExpired> RequestExpired { get; }

        public PortfolioListener()
        {
            InstanceState(x => x.CurrentState, this.Created, this.Listening);

            Event(() => this.Notify, x => x.CorrelateById(m => m.Message.ListenerId));

            Event(() => this.RequestSended, x => x.CorrelateById(m => m.Message.RequestListenerId));

            Event(() => this.RequestExpired, x => x.CorrelateById(m => m.Message.RequestListenerId));

            Event(() => this.ResponseReceived, x => x.CorrelateById(m => m.Message.RequestListenerId));

            Initially(
                When(this.Notify)
                    .Then(x => x.Instance.CorrelationId = x.Data.ListenerId)
                    .TransitionTo(this.Listening)
                );

            During(this.Listening,
                When(this.RequestSended)
                    .If(c => c.Instance.CorrelationId == c.Data.RequestListenerId,
                        c => c
                        .PublishAsync(context =>
                        {
                            var scheduleId = Guid.NewGuid();

                            context.Instance.ScheduleRequests.Add((requestId: context.Data.RequestId, scheduleId));
                            Console.WriteLine("Start schedule: " + context.Data.RequestId + Environment.NewLine);
                            return context.Init<IStartScheduleRequest>(new
                            {
                                ScheduleId = scheduleId,
                                context.Data.RequestId,
                                context.Data.RequestListenerId
                            });
                        })
                        ),

                When(this.RequestExpired)
                    .Then(x =>
                    {
                        x.Instance.Responses.Add((id: x.Data.RequestId, isSucceeded: "Unsucceeded"));
                    }),

                When(this.ResponseReceived)
                    .If(c => !c.Instance.Responses.Select(x => x.id).Contains(c.Data.RequestId) &&
                             c.Instance.ScheduleRequests.Select(x => x.requestId).Contains(c.Data.RequestId),
                        c => c
                        .PublishAsync(context => context.Init<IEndScheduleRequest>(new
                        {
                            ScheduleId = context.Instance.ScheduleRequests.FirstOrDefault(x => x.requestId == context.Data.RequestId).ExpirationTokenId.Value,
                            context.Data.RequestId,
                            context.Data.RequestListenerId
                        }))
                        .Then(x =>
                        {
                            Console.WriteLine($"Success received: {x.Data.RequestId} | {x.Data.IsSucceeded}");
                            x.Instance.Responses.Add((id: x.Data.RequestId, isSucceeded: x.Data.IsSucceeded));
                        }))
                );

            DuringAny(
                When(this.RequestExpired)
                    .If(c => c.Instance.Responses.Count == 5,
                    c => c.Finalize()),

                When(this.ResponseReceived)
                    .If(c => c.Instance.Responses.Count == 5,
                    c => c.Finalize())
                );

            SetCompletedWhenFinalized();
        }
    }

    public class PortfolioScheduler : MassTransitStateMachine<ScheduleRequest>
    {
        public State Scheduling { get; }

        public Event<IStartScheduleRequest> StartScheduling { get; }

        public Event<IEndScheduleRequest> EndScheduling { get; }

        public Event<IRequestExpired> RequestExpired { get; }

        public Schedule<ScheduleRequest, IRequestExpired> ScheduleExpired { get; }

        public PortfolioScheduler()
        {
            InstanceState(x => x.CurrentState, this.Scheduling);

            Event(() => this.StartScheduling, x => x.CorrelateById(m => m.Message.ScheduleId));
            Event(() => this.EndScheduling, x => x.CorrelateById(m => m.Message.ScheduleId));
            Event(() => this.RequestExpired, x => x.CorrelateById(m => m.Message.ScheduleId));

            Schedule(() => this.ScheduleExpired, x => x.ExpirationTokenId, x => x.Delay = TimeSpan.FromSeconds(5));

            Initially(
                When(this.StartScheduling)
                    .Then(x =>
                    {
                        x.Instance.CorrelationId = x.Data.ScheduleId;
                        x.Instance.RequestId = x.Data.RequestId;
                        x.Instance.RequestListenerId = x.Data.RequestListenerId;
                    })
                    .Schedule(this.ScheduleExpired,
                            context => context.Init<IRequestExpired>(new
                            {
                                ScheduleId = context.Instance.CorrelationId,
                                context.Data.RequestId,
                                context.Data.RequestListenerId
                            }))
                    .TransitionTo(this.Scheduling)
                );

            During(this.Scheduling,
                When(this.RequestExpired)
                    .Then(x => Console.WriteLine($"Time is up: {x.Data.RequestId}"))
                    .PublishAsync(x => x.Init<IExipireRequestInListener>(new
                    {
                        ScheduleId = x.Instance.CorrelationId,
                        x.Data.RequestId,
                        x.Data.RequestListenerId
                    }))
                    .Finalize(),

                When(this.EndScheduling)
                    .Then(x => Console.WriteLine($"End scheduling: {x.Data.RequestId}"))
                    .Finalize());

            SetCompletedWhenFinalized();
        }

        public Portfolio Run(IBus bus)
        {
            var p = new Portfolio();

            bus.Publish<INotifyListener>(new
            {
                ListenerId = p.id
            });

            return p;
        }
    }

    public class PortfolioRequestListener : RequestListener { }

    public class Portfolio : BusOperation
    {
        public List<BrandPortfolio> Brands { get; set; } = new List<BrandPortfolio>();

        public Portfolio() : base()
        {
            this.id = Guid.NewGuid();

            foreach (var s in "vf;otelo;kabel;dsl;unity".Split(';'))
            {
                this.Brands.Add(new BrandPortfolio());
            }
        }
    }

    public class BrandPortfolio : MessageBase
    {

    }

    public class BusOperation
    {
        public Guid id { get; set; }

        public BusOperation()
        {
            this.id = Guid.NewGuid();
        }
    }
}
