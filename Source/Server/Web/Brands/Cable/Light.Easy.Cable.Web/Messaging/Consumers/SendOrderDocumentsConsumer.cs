namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using AutoMapper;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using MassTransit.MessageData;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class SendOrderDocumentsConsumer : IConsumer<ISendOrderDocumentsRequest>
    {
        private readonly IMessageDataRepository messageDataRepository;
        private readonly ICableService cableService;
        private readonly IMapper mapper;
        private readonly IBus bus;
        private readonly ILogger logger;

        private readonly IBookingService bookingService;
        public SendOrderDocumentsConsumer(IMessageDataRepository messageDataRepository,
            ICableService cableService, IMapper mapper,
            IBus bus, ILogger<SendOrderDocumentsConsumer> logger,
            IBookingService bookingService)
        {
            this.messageDataRepository = messageDataRepository;
            this.cableService = cableService;
            this.mapper = mapper;
            this.bus = bus;
            this.logger = logger;
            this.bus = bus;
            this.bookingService = bookingService;
        }

        public async Task Consume(ConsumeContext<ISendOrderDocumentsRequest> context)
        {
            var contextPrincipal = EasyPrincipal.FromToken(context.Message.Context.Data.Authorization);

            try
            {
                var orderBase = new OrderBase()
                {
                    order = JsonConvert.DeserializeObject<OrderBase.Order>((context.Message.Context.model).Orders[0].SupportData.ToString())
                };

                var oContextOrederBase = new OperationContext()
                {
                    ParentId = context.Message.CorrelationId,
                    Model = orderBase,
                    Principal = contextPrincipal,
                    Id = System.Guid.NewGuid()
                };

                var res = this.cableService.GetDocuments(oContextOrederBase);

                if (!res.Ok)
                {
                    throw new Exception(res.Error.Detail.Text);
                }

                var req = JsonConvert.DeserializeObject<OrderDocumentsBase>(res.Result.Raw);
                List<SendOrderDocumentsResponseItem> sendBack = new List<SendOrderDocumentsResponseItem>();

                //var contractSummaryOrderBase = orderBase.order.agreements?.contractSummary?.contractSummaryId;
                var addressIdOrderBase = orderBase.order.cable?.Private?.customer?.addressId;

                var contextModel = context.Message.Context.Unwrap().Model;
                ProcessDTO process = contextModel as ProcessDTO;
                process.Id = context.Message.CorrelationId;
                this.ValidateProcess(process, contextPrincipal);
                process = await this.bookingService.Auto(process); //automapper is not working for adress flat to class Prosess to ProcessDto
                OrderDTO currentOrder = process.Orders[0];
                //currentOrder.Customer = process.Customer;
                var fileNames = string.Empty;

                foreach (var file in req.orderDocuments.cable)
                {
                    byte[] bytes = Convert.FromBase64String(file.data);
                    string fileName = $"{context.Message.Context.Id}_{file.filename}";
                    fileNames += fileName;
                    await bus.Publish<IBlobFileUploadRequest>(new
                    {
                        ContainerName = BlobContainers.Contracts,
                        BlobName = fileName,
                        ContentType = "application/pdf",
                        Data = bytes
                    });

                    var sendOrderDocuments = new SendOrderDocumentsResponseItem()
                    {
                        Pdf = await this.messageDataRepository.PutBytes(bytes),
                        FileName = $"{fileName}"
                    };
                    sendBack.Add(sendOrderDocuments);

                    currentOrder = await this.bookingService.AddDocumentToOrderAsync(new AddDocumentToOrder()
                    {
                        orderId = currentOrder.Id,
                        document = new Easy.Domain.Shared.Models.Document
                        {
                            //ContractSummaryId = contractSummaryOrderBase,
                            Name = sendOrderDocuments.FileName,
                            Type = EDocumentType.contract | EDocumentType.contractsummary,
                            Content = file.data,
                            ContentType = "application/pdf"
                        },
                        username = contextPrincipal.Username
                    });
                }

                //take info for logs only from original request-Support Data- not from previos saga instanse info
                await this.cableService.PublishJournalAsync(context.Message.CorrelationId,
                    contextPrincipal, ERequestState.done, EJournalType.bookingPrint,
                    $"ActivationType:{currentOrder.ActivationType}" +
                    $"/FileNames:{fileNames}" +
                    $"/AddressId:{addressIdOrderBase ?? string.Empty}");
                // +$"/CotractSummaryId:{contractSummaryOrderBase ?? string.Empty}");
                await context.RespondAsync<ISendOrderDocumentsResponse>(new { Items = sendBack, context.Message.CorrelationId });
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Problem with init Order:{context.Message.CorrelationId}{ex.Message}/{ex}");
                await this.cableService.PublishJournalAsync(context.Message.CorrelationId,
                   contextPrincipal, ERequestState.failed, EJournalType.exception,
                       $"error{context.Message.CorrelationId}{ex.Message}/{ex}");
                throw;
            }
        }

        private void ValidateProcess(ProcessDTO process,
            EasyPrincipal user)
        {
            process.Created = DateTime.Now;
            process.Creator = user.Identity.Name;

            if (process.Orders != null)
            {
                process.Orders.ForEach(x =>
                {
                    x.Created = DateTime.Now;
                    x.Creator = user.Identity.Name;
                });
            }
        }
    }
}
