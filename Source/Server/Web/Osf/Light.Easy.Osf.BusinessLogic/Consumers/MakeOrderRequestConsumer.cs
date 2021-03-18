namespace Light.Easy.Osf.BusinessLogic.Consumers
{
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Messages;
    using MassTransit;
    using System;
    using System.Threading.Tasks;

    class MakeOrderRequestConsumer : IConsumer<IMakeOrderRequest>
    {
        private readonly IOrderService orderService;

        public MakeOrderRequestConsumer(IOrderService orderService)
        {
            this.orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        }

        public async Task Consume(ConsumeContext<IMakeOrderRequest> context) => await this.orderService.MakeOrder(context.Message.Context);
    }
}
