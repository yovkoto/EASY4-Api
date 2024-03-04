namespace Light.Easy.Web.Store.Messaging
{
    using System;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Delivery;
    using Light.Easy.Domain.Messaging.Requests;
    using MassTransit;

    public class PortfolioStateMachine : MassTransitStateMachine<PortfolioBusRequest>
    {
        public PortfolioStateMachine()
        {
            this.InstanceState(x => x.CurrentState, this.Idle, this.Created, this.Listening);

            this.Event(() => this.Initialize, x => x.CorrelateById(m => m.Message.ListenerId));

            this.Event(() => this.RequestSended, x => x.CorrelateById(m => m.Message.ListenerId));

            this.Event(() => this.RequestAccepted, x => x.CorrelateById(m => m.Message.ListenerId));

            this.Event(() => this.RequestExpired, x => x.CorrelateById(m => m.Message.ListenerId));

            this.Event(() => this.ResponseReceived, x => x.CorrelateById(m => m.Message.ListenerId));

            this.Schedule(() => this.ProcessExpired, x => x.ExpirationTokenId, x =>
            {
                x.Delay = TimeSpan.FromMilliseconds(Domain.Messaging.Defaults.TimeoutSaga);
            });

            this.Initially(
                this.When(this.Initialize)
                    .Then(x =>
                    {
                        x.Saga.CorrelationId = x.Message.ListenerId;
                        x.Saga.ExpirationTokenId = x.Message.ListenerId;
                    })
                    .Schedule(
                        this.ProcessExpired,
                        context => context.Init<IPortfolioRequestExpired>(new
                        {
                            ListenerId = context.Saga.CorrelationId,
                            ExpirationTokenId = context.Saga.CorrelationId
                        }))
                    .TransitionTo(this.Idle));

            this.During(
                this.Idle,
                this.When(this.RequestSended)
                .Then(x =>
                {
                })
                .TransitionTo(this.Listening));

            this.During(
                this.Listening,
                this.When(this.RequestAccepted)
                    .Then(x =>
                    {
                        x.Saga.ApplyState(new BrandDTO() { Id = x.Message.RequestId, State = Domain.Common.Enums.ERequestState.running });
                    }),
                this.When(this.ResponseReceived)
                    .Then(x =>
                    {
                        x.Saga.ApplyState(x.Message.Portfolio);
                    })
                    .If(x => x.Saga.Complete, y => y.Finalize()));

            this.DuringAny(
                this.When(this.RequestExpired)
                     .Then(x =>
                     {
                         x.Saga.Finish();
                     })
                     .Finalize());

            this.Finally(x => x.PublishAsync(y => y.Init<IPortfolioDelivery>(new
            {
                Result = y.Saga.GetResult()
            })));

            // DuringAny(
            //    When(this.RequestExpired)
            //         .Then(x =>
            //         {
            //             x.Instance.Finish();
            //         })
            //         //.PublishAsync(x => x.Init<IPortfolioDelivery>(new
            //         //{
            //         //    Result = x.Instance
            //         //}))
            //         .Finalize()

            // //When(this.ResponseReceived)
            //    //     .If(x => x.Instance.Complete, x => x.Finalize())
            //    //     .PublishAsync(x => x.Init<IPortfolioDelivery>(new
            //    //     {
            //    //         Result = x.Instance
            //    //     }))
            //    );
            this.SetCompletedWhenFinalized();
        }

        public State Idle { get; }

        public State Created { get; }

        public State Listening { get; }

        public Event<INotifyListener> Initialize { get; }

        public Event<IPortfolioRequest> RequestSended { get; }

        public Event<IPortfolioRequestAccepted> RequestAccepted { get; }

        public Event<IPortfolioResponse> ResponseReceived { get; }

        public Event<IPortfolioRequestExpired> RequestExpired { get; }

        public Schedule<PortfolioBusRequest, IPortfolioRequestExpired> ProcessExpired { get; }

        public class StateRequestExpired
        {
            public Guid ExpirationTokenId { get; set; }
        }
    }
}
