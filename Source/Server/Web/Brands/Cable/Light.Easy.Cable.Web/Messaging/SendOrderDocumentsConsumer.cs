namespace Light.Easy.Cable.Web.Messaging
{
    using AutoMapper;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class SendOrderDocumentsConsumer : IConsumer<ISendOrderDocumentsRequest>
    {
        private readonly IBrandApiService brandApiService;
        private readonly IMapper mapper;
        private readonly IBus bus;
        private readonly ILogger logger;

        public SendOrderDocumentsConsumer(IBrandApiService brandApiService, IMapper mapper, IBus bus, ILogger<SendOrderDocumentsConsumer> logger)
        {
            this.brandApiService = brandApiService;
            this.mapper = mapper;
            this.bus = bus;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<ISendOrderDocumentsRequest> context)
        {
            var orderBase = new OrderBase()
            {
                order = JsonConvert.DeserializeObject<Domain.Model.OrderBase.Order>((context.Message.Context.model).Orders[0].SupportData.ToString())
            };

            IApiResponse<OrderResponse> result = this.brandApiService.Run<OrderResponseModel, OrderResponse>(new OrderRequest(new OperationContext() { Model = orderBase }));

            if (!result.Ok)
            {
                throw new EasyException(ErrorCodes.Booking.InitiateFailed, result.Error);
            }

            var req = JsonConvert.DeserializeObject<OrderDocumentsBase>(result.Result.Raw);

            var pdfs = new List<byte[]>();
            var pdfNames = new List<string>();

            foreach (var file in req.orderDocuments.cable)
            {
                byte[] bytes = Convert.FromBase64String(file.data);
                string fileName = $"{context.Message.Context.Id}_{file.filename}";
                pdfs.Add(bytes);
                pdfNames.Add(fileName);

                await bus.Publish<IBlobFileUploadRequest>(new
                {
                    ContainerName = BlobContainers.Contracts,
                    BlobName = fileName,
                    ContentType = "application/pdf",
                    Data = bytes
                });

                await this.bus.Publish<ISendOrderDocumentsResponse>(new { Pdf = bytes, FileName = fileName, CorrelationId = context.Message.CorrelationId });
            }
        }
    }
}
