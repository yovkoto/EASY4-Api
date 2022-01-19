namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using AutoMapper;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Security;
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
        private readonly IBrandApiService brandApiService;
        private readonly IMapper mapper;
        private readonly IBus bus;
        private readonly ILogger logger;

        public SendOrderDocumentsConsumer(IMessageDataRepository messageDataRepository, IBrandApiService brandApiService, IMapper mapper, IBus bus, ILogger<SendOrderDocumentsConsumer> logger)
        {
            this.messageDataRepository = messageDataRepository;
            this.brandApiService = brandApiService;
            this.mapper = mapper;
            this.bus = bus;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<ISendOrderDocumentsRequest> context)
        {
            try
            {
                var orderBase = new OrderBase()
                {
                    order = JsonConvert.DeserializeObject<OrderBase.Order>((context.Message.Context.model).Orders[0].SupportData.ToString())
                };

                IApiResponse<OrderResponse> result = this.brandApiService.Run<OrderResponseModel, OrderResponse>(new OrderDocumentsRequest(new OperationContext() { Model = orderBase }));

                if (!result.Ok)
                {
                    throw new Exception(result.Error.Detail.Text);
                }

                var req = JsonConvert.DeserializeObject<OrderDocumentsBase>(result.Result.Raw);

                List<SendOrderDocumentsResponseItem> sendBack = new List<SendOrderDocumentsResponseItem>();

                foreach (var file in req.orderDocuments.cable)
                {
                    byte[] bytes = Convert.FromBase64String(file.data);
                    string fileName = $"{context.Message.Context.Id}_{file.filename}";
                    await bus.Publish<IBlobFileUploadRequest>(new
                    {
                        ContainerName = BlobContainers.Contracts,
                        BlobName = fileName,
                        ContentType = "application/pdf",
                        Data = bytes
                    });

                    sendBack.Add(new SendOrderDocumentsResponseItem()
                    {
                        Pdf = await this.messageDataRepository.PutBytes(bytes),
                        FileName = $"{context.Message.Context.Id}_{fileName}"
                    });
                }

                await context.RespondAsync<ISendOrderDocumentsResponse>(new { Items = sendBack, context.Message.CorrelationId });
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Problem with Order parentid:{context.Message.CorrelationId}{ex.Message}/{ex}");
                throw;
            }
        }
    }
}
