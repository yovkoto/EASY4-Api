namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Services;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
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
            var contextPrincipal = EasyPrincipal.FromToken(context.Message.OperationContext.Data.Authorization);
            try
            {
                var orderBase = new OrderBase()
                {
                    order = JsonConvert.DeserializeObject<OrderBase.Order>((context.Message.OperationContext.model).Orders[0].SupportData.ToString())
                };

                var oContextOrederBase = new OperationContext()
                {
                    ParentId = context.Message.CorrelationId,
                    Model = orderBase,
                    Principal = contextPrincipal,
                    Id = System.Guid.NewGuid()//every requst with own guid
                };

                var res = this.cableService.GetOrdersId(oContextOrederBase);
                if (res.Error?.ApiError != null)
                {
                    throw new Exception(res.Error.ApiError.Detail.Text);
                }

                var contractSummaryOrderBase = orderBase.order.agreements?.contractSummary?.contractSummaryId;
                var addressIdOrderBase = orderBase.order.cable?.Private?.customer?.addressId;

                var contextModel = context.Message.OperationContext.Unwrap().Model;
                ProcessDTO process = contextModel as ProcessDTO;
                OrderDTO currentOrder = process.Orders[0];
                currentOrder.Customer = process.Customer; //automap is not working for contract customerID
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

                await this.cableService.PublishJournalAsync(context.Message.CorrelationId,
                    contextPrincipal, ERequestState.done, EJournalType.bookingConfirm,
                        $"ActivationType:{currentOrder.ActivationType}" +
                        $"/OrderIds:{ordersName}" +
                        $"/AddressId:{addressIdOrderBase ?? string.Empty}" +
                        $"/CotractSummaryId:{contractSummaryOrderBase ?? string.Empty}");
                await context.RespondAsync<IOrdersResponse>(new { context.Message.CorrelationId, OrdersIds = res });
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Problem with confirm Order:{context.Message.CorrelationId}{ex.Message}/{ex}");
                await this.cableService.PublishJournalAsync(context.Message.CorrelationId,
                     contextPrincipal, ERequestState.failed, EJournalType.exception,
                        $"error{context.Message.CorrelationId}{ex.Message}/{ex}");
                throw;
            }
        }
    }
}

