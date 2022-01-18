namespace Light.Easy.Cable.Web.Messaging.Sagas
{
    using AutoMapper;
    using Automatonymous;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using MassTransit.Saga;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class OrderState : SagaStateMachineInstance, ISagaVersion
    {
        public OrderState()
        {
            this.Pdfs = new List<byte[]>();
            this.PdfFileNames = new List<string>();
        }

        public int CurrentState { get; set; }

        public Guid CorrelationId { get; set; }

        public Guid? ExpirationTokenId { get; set; }

        public string AuthToken { get; internal set; }

        public OperationContextTyped<ProcessDTO> OperationContext { get; internal set; }

        public List<byte[]> Pdfs { get; set; }

        public List<string> PdfFileNames { get; set; }

        public int Version { get; set; }

        public string ServicessAddressId { get; set; }

        public Uri ResponseAddress { get; set; }

        public Guid? RequestId { get; set; }
    }


    public class OrderStateMachine : MassTransitStateMachine<OrderState>
    {
        private readonly ILogger logger;
        private readonly IMapper mapper;

        public OrderStateMachine(ILogger<OrderStateMachine> logger, IMapper mapper, IEndpointNameFormatter formatter)
        {
            this.logger = logger;
            this.mapper = mapper;

            InstanceState(x => x.CurrentState, OrderDocuments);

            Event(() => ServicesAddressRequest, x => x.CorrelateById(context => context.Message.CorrelationId));

            Event(() => ServicesAddressResponse, x => x.CorrelateById(context => context.Message.CorrelationId));

            Event(() => OrderStartRequest, x => x.CorrelateById(context => context.Message.CorrelationId));

            Event(() => Expired, x => x.CorrelateById(context => context.Message.CorrelationId));

            Schedule(() => ProcessExpired, x => x.ExpirationTokenId, x =>
            {
                x.Delay = TimeSpan.FromSeconds(Domain.Constants.OrderTimeoutRequestSecs);
            });

            Request(() => SendOrderDocuments);

            Initially(
                When(ServicesAddressRequest)
                .Then(x => // save the auth token for using when we need the user
                {
                    x.Instance.AuthToken = x.Data.OperationContext.Data.Authorization;
                }),

                When(ServicesAddressResponse)
                .Then(x => // save the servicess address id response for using when we need it
                {
                    if (x.Data.ServiceAddresses != null && x.Data.ServiceAddresses.Count > 0 && !string.IsNullOrEmpty(x.Data.ServiceAddresses[0].addressId))
                    {
                        x.Instance.ServicessAddressId = x.Data.ServiceAddresses[0].addressId;
                    }
                }),

                When(OrderStartRequest)
                .Then(x => this.logger.LogInformation($"booking by: {EasyPrincipal.FromToken(x.Instance.AuthToken).Identity.Name}"))
                .Then(context =>
                {
                    if (!context.TryGetPayload(out SagaConsumeContext<OrderState, IOrderStartRequestMessage> payload))
                    {
                        throw new Exception("Unable to retrieve required payload for callback data.");
                    }

                    context.Instance.RequestId = payload.RequestId;
                    context.Instance.ResponseAddress = payload.ResponseAddress;
                })
                .Request(SendOrderDocuments, x => x.Init<ISendOrderDocumentsRequest>(new
                {
                    x.Instance.CorrelationId,
                    Context = x.Data.OperationContext
                })).TransitionTo(SendOrderDocuments.Pending));

            During(SendOrderDocuments.Pending,
                When(SendOrderDocuments.Completed)
               .Then(async x =>
               {
                   for (int i = 0; i < x.Data.Items.Length; i++)
                   {
                       var pdfBytes = await x.Data.Items[i].Pdf.Value;
                       string fileName = x.Data.Items[i].FileName;
                       x.Instance.Pdfs.Add(pdfBytes);
                       x.Instance.PdfFileNames.Add(fileName);
                   }
               })
               .ThenAsync(async context =>
               {
                   var endpoint = await context.GetSendEndpoint(context.Instance.ResponseAddress);
                   await endpoint.Send<IOrderStartResponseMessage>(new
                   {
                       context.Data.Items
                   }, r => r.RequestId = context.Instance.RequestId);
               }).Finalize(),

              When(SendOrderDocuments.Faulted)
              .ThenAsync(async context =>
              {
                  var endpoint = await context.GetSendEndpoint(context.Instance.ResponseAddress);
                  await endpoint.Send<IOrderStartResponseMessage>(new
                  {
                      context.Instance.CorrelationId,
                      Error = context.Data.Exceptions.FirstOrDefault()?.Message
                  }, r => r.RequestId = context.Instance.RequestId);
              }).Finalize());

            DuringAny(
              When(Expired)
                   .Then(x =>
                   {
                       logger.LogWarning("timeout!!!!!" + x.Data.CorrelationId);
                   })
                   .Finalize());

            SetCompletedWhenFinalized();
        }

        public State OrderDocuments { get; private set; }

        public Event<IServicesAddressRequest> ServicesAddressRequest { get; private set; }

        public Event<IServicesAddressResponse> ServicesAddressResponse { get; private set; }

        public Event<IOrderStartRequestMessage> OrderStartRequest { get; private set; }

        public Event<IExpired> Expired { get; private set; }

        public Schedule<OrderState, IExpired> ProcessExpired { get; private set; }

        public Request<OrderState, ISendOrderDocumentsRequest, ISendOrderDocumentsResponse> SendOrderDocuments { get; private set; }
    }
}
