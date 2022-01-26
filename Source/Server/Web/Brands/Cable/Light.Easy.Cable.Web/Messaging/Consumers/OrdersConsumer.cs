namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Services;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class OrdersConsumer : IConsumer<IOrdersRequest>
    {
        private readonly IBus bus;
        private readonly IBookingService bookingService;
        private readonly ICableService cableService;
        private readonly ILogger logger;


        public OrdersConsumer(ICableService cableService,
            IBus bus,
            IBookingService bookingService,
            ILogger<OrdersConsumer> logger)
        {
            this.cableService = cableService;
            this.bus = bus;
            this.bookingService = bookingService;
            this.logger = logger;
    }
        public async Task Consume(ConsumeContext<IOrdersRequest> context)
        {
            try
            {
                var res = this.cableService.GetOrdersId(context.Message.OperationContext);
                if (res.Error?.ApiError != null)
                {
                    throw new Exception(res.Error.ApiError.Detail.Text);
                }
                var contextModel = context.Message.OperationContext.Unwrap().Model;
                EasyPrincipal contextPrincipal = EasyPrincipal.FromToken(context.Message.AuthToken);
                ProcessDTO process = contextModel as ProcessDTO;
                OrderDTO currentOrder = process.Orders[0];
                currentOrder.Customer = process.Customer;
                var ordersName = string.Empty;
                if (!String.IsNullOrEmpty(res.orders?.cable?.id))
                {
                    var cableid = res.orders.cable.id;
                    ordersName += $"oder cable {cableid}";
                    await this.bookingService.AddContractToOrderAsync(currentOrder, (c) =>
                    {
                        c.ContractId = cableid;
                    });
                }
                if (!String.IsNullOrEmpty(res.orders?.dsl?.id))
                {
                    var dslid = res.orders.dsl.id;
                    ordersName += $"oder dsl {dslid}";
                    await this.bookingService.AddContractToOrderAsync(currentOrder, (c) =>
                    {
                        c.ContractId = dslid;
                    });
                }
                await this.cableService.PublishJournalAsync(context.Message.CorrelationId, contextPrincipal, ERequestState.done, EJournalType.bookingConfirm, $"{currentOrder.ActivationType}/{ordersName}");
                await context.RespondAsync<IOrdersResponse>(new { context.Message.CorrelationId, OrdersIds = res });
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Problem with confirm Order:{context.Message.CorrelationId}{ex.Message}/{ex}");
                throw;
            }
        }
    }
}

