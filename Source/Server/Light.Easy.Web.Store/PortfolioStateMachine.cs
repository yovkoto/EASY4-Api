using Automatonymous;
using Automatonymous.Contexts;
using GreenPipes;
using Light.Easy.Domain.Common;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Messaging;
using Light.Easy.Domain.Messaging.Abstractions;
using Light.Easy.Domain.Messaging.Delivery;
using Light.Easy.Domain.Messaging.Requests;
using Light.Easy.Domain.Messaging.State;
using Light.Easy.Domain.Security;
using Light.Easy.Web.Store.Consumers.Schedule;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Light.Easy.Web.Store
{
    public class PortfolioStateMachine : MassTransitStateMachine<PortfolioBusRequest>
    {
        public State Idle { get; }

        public State Created { get; }

        public State Listening { get; }

        public Event<INotifyListener> Initialize { get; }

        public Event<IPortfolioRequest> RequestSended { get; }

        public Event<IPortfolioRequestAccepted> RequestAccepted { get; }

        public Event<IPortfolioResponse> ResponseReceived { get; }

        public Event<IPortfolioRequestExpired> RequestExpired { get; }

        public Schedule<PortfolioBusRequest, IPortfolioRequestExpired> ProcessExpired { get; }

        public class StateRequestExpired {
            public Guid ExpirationTokenId {get;set;}
        }

        public PortfolioStateMachine()
        {
            InstanceState(x => x.CurrentState, this.Idle, this.Created, this.Listening);

            Event(() => this.Initialize, x => x.CorrelateById(m => m.Message.ListenerId));

            Event(() => this.RequestSended, x => x.CorrelateById(m => m.Message.ListenerId));

            Event(() => this.RequestAccepted, x => x.CorrelateById(m => m.Message.ListenerId));

            Event(() => this.RequestExpired, x => x.CorrelateById(m => m.Message.ListenerId));

            Event(() => this.ResponseReceived, x => x.CorrelateById(m => m.Message.ListenerId));

            Schedule(() => this.ProcessExpired, x => x.ExpirationTokenId, x =>
            {
                x.Delay = TimeSpan.FromMilliseconds(Domain.Messaging.Defaults.TimeoutSaga);
            });

            Initially(
                When(this.Initialize)
                    .Then(x =>
                    {
                        Console.WriteLine("Notified:" + x.Instance.CorrelationId);
                        x.Instance.CorrelationId = x.Data.ListenerId;
                        x.Instance.ExpirationTokenId = x.Data.ListenerId;
                    })
                    .Schedule(this.ProcessExpired,
                        context => context.Init<IPortfolioRequestExpired>(new
                        {
                            ListenerId = context.Instance.CorrelationId,
                            ExpirationTokenId = context.Instance.CorrelationId
                        }))
                    .TransitionTo(this.Idle)
                );

            During(this.Idle,
                When(this.RequestSended)
                .Then(x=> {
                    Console.WriteLine("Listening:" + x.Data.ListenerId);
                })
                .TransitionTo(this.Listening));

            During(this.Listening,
                When(this.RequestAccepted)
                    .Then(x=> {
                        Console.WriteLine("Accepted:" + x.Data.ListenerId);
                        x.Instance.ApplyState(new BrandDTO() { Id = x.Data.RequestId, state = Domain.Common.Enums.ERequestState.running });
                    }),
                //When(this.RequestExpired)
                //    .Then(x=>{
                //        Console.WriteLine("timeout!!!!!");
                //        x.Instance.Finish();
                //    }).Finalize(),
                When(this.ResponseReceived)
                    .Then(x => {
                        Console.WriteLine("  => " + x.Data.RequestId + "/" + x.Data.ListenerId);
                        x.Instance.ApplyState(x.Data.Portfolio);
                    })
                    .If(x=>x.Instance.Complete, y => y.Finalize())
                );

            DuringAny(
                When(this.RequestExpired)
                     .Then(x =>
                     {
                         Console.WriteLine("timeout!!!!!" + x.Data.ListenerId);
                         x.Instance.Finish();
                     })
                     .Finalize()
            );

            Finally(x => x.PublishAsync(y => y.Init<IPortfolioDelivery>(new
            {
                Result = y.Instance.GetResult()
            })));

            //DuringAny(
            //    When(this.RequestExpired)
            //         .Then(x =>
            //         {
            //             Console.WriteLine("timeout!!!!!");
            //             x.Instance.Finish();
            //         })
            //         //.PublishAsync(x => x.Init<IPortfolioDelivery>(new
            //         //{
            //         //    Result = x.Instance
            //         //}))
            //         .Finalize()

            //    //When(this.ResponseReceived)
            //    //     .If(x => x.Instance.Complete, x => x.Finalize())
            //    //     .PublishAsync(x => x.Init<IPortfolioDelivery>(new
            //    //     {
            //    //         Result = x.Instance
            //    //     }))
            //    );
            SetCompletedWhenFinalized();
        }
    }
}
