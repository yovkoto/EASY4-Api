namespace Light.Easy.Cable.Web.Messaging
{
    using AutoMapper;
    using Automatonymous;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;

    public class OrderState : SagaStateMachineInstance
    {
        public string CurrentState { get; set; }

        public Guid CorrelationId { get; set; }

        public Guid? ExpirationTokenId { get; set; }

        public OperationContextTyped<ProcessDTO> OperationContext { get; internal set; }
    }


    public class OrderStateMachine : MassTransitStateMachine<OrderState>
    {
        private readonly ICableService brandService;
        private readonly ILogger logger;
        private readonly IMapper mapper;

        public OrderStateMachine(ILogger<OrderStateMachine> logger, IMapper mapper)
        {
            this.logger = logger;
            this.mapper = mapper;

            InstanceState(x => x.CurrentState);

            Event(() => this.OrderStartRequest, x =>
            {
                x.CorrelateById(x => x.CorrelationId, m => m.Message.CorrelationId);

                x.SetSagaFactory(context =>
                {
                    return new OrderState
                    {
                        CorrelationId = context.Message.CorrelationId,
                        OperationContext = context.Message.OperationContext
                    };
                });
            });

            Schedule(() => this.ProcessExpired, x => x.ExpirationTokenId, x =>
            {
                x.Delay = TimeSpan.FromSeconds(Domain.Constants.OrderTimeoutRequestSecs);
            });

            Initially(
                When(OrderStartRequest)
                .Then(x => this.logger.LogInformation($"booking by: {x.Data.OperationContext.Principal.Identity.Name}"))
                .PublishAsync(x => x.Init<ISendOrderDocumentsRequest>(new
                {
                    Model = x.Data.OperationContext
                }))
                .Then(async x => await this.brandService.InitiateAsync(x.Data.OperationContext.Unwrap()))
                .Then(x => { }) // TODO
                .Then(x => { }) // TODO
                .TransitionTo(Started));

            DuringAny(
              When(this.Expired)
                   .Then(x =>
                   {
                       logger.LogWarning("timeout!!!!!" + x.Data.CorrelationId);
                   })
                   .Finalize());

            SetCompletedWhenFinalized();
        }

        public State Started { get; private set; }

        public Event<IOrderStartRequestMessage> OrderStartRequest { get; private set; }
        public Event<IExpired> Expired { get; private set; }

        public Schedule<OrderState, IExpired> ProcessExpired { get; private set; }
    }
}
