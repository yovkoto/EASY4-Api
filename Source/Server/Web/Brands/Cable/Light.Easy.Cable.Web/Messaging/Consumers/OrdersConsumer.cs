namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using Light.Easy.Domain.Shared.Error;
    using MassTransit;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class OrdersConsumer : IConsumer<IOrdersRequest>
    {
        private readonly ICableService cableService;

        public OrdersConsumer(ICableService cableService)
        {
            this.cableService = cableService;
        }
        public async Task Consume(ConsumeContext<IOrdersRequest> context)
        {
            var res = this.cableService.GetOrdersId(context.Message.OperationContext);
            if (res.Error?.ApiError != null)
            {
                throw new Exception(res.Error.ApiError.Detail.Text);
            }

            //await context.Publish<IOrdersResponse>(new { context.Message.CorrelationId, OrdersIds = res.orders });

            await context.RespondAsync<IOrdersResponse>(new { context.Message.CorrelationId, OrdersIds = res.orders });
        }

    }
}

