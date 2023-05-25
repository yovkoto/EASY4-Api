namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Threading.Tasks;

    public class OrdersConsumer : IConsumer<IOrdersRequest>
    {
        private readonly IBookingService bookingService;
        private readonly ICableService cableService;
        private readonly ILogger logger;


        public OrdersConsumer(ICableService cableService,
            IBookingService bookingService,
            ILogger<OrdersConsumer> logger)
        {
            this.cableService = cableService;
            this.bookingService = bookingService;
            this.logger = logger;
        }
        public async Task Consume(ConsumeContext<IOrdersRequest> context)
        {
            var contextPrincipal = EasyPrincipal.FromToken(context.Message.OperationContext.Data.Authorization);
            /*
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

                var res = this.cableService.CreateOrder(oContextOrederBase);
                if (res.Error?.ApiError != null)
                {
                    throw new Exception($"{res.Error.ApiError.Detail.Text};{res.Error.ApiError.Status}");
                }

                var contractSummaryOrderBase = orderBase.order.Agreements?.ContractSummary?.ContractSummaryId;
                var addressIdOrderBase = orderBase.order.Cable?.Private?.Customer?.AddressId;

                var contextModel = context.Message.OperationContext.Unwrap().Model;
                ProcessDTO process = contextModel as ProcessDTO;
                OrderDTO currentOrder = process.Orders[0];
                currentOrder.Customer = process.Customer;
                var ordersName = string.Empty;

                //TODO allow many contract ids within the same orderid
                if (!String.IsNullOrEmpty(res.orders?.cable?.id))
                {
                    ordersName += $"{res.orders.cable.id},";
                }

                if (!String.IsNullOrEmpty(res.orders?.dsl?.id))
                {
                    ordersName += $"{res.orders.dsl.id}";
                }

                if (!String.IsNullOrEmpty(ordersName))
                {
                    await this.bookingService.AddContractToOrderAsync(currentOrder, (c) =>
                    {
                        c.ContractId = ordersName;
                    });
                }
                await this.cableService.PublishJournalAsync(context.Message.CorrelationId,
                    contextPrincipal, ERequestState.done, EJournalType.bookingConfirm,
                        $"ActivationType:{currentOrder.ActivationType}" +
                        $"/OrderIds(cable,dsl):{ordersName}" +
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
            */
        }
    }
}

