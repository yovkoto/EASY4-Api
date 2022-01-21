namespace Light.Easy.Cable.Web.Messaging.Sagas
{
    using AutoMapper;
    using Automatonymous;
    using Light.Easy.Cable.Domain.Response;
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
        public OrderResponse OrdersIds { get; set; }
    }


    public class OrderStateMachine : MassTransitStateMachine<OrderState>
    {
        private readonly ILogger logger;
        private readonly IMapper mapper;

        public OrderStateMachine(ILogger<OrderStateMachine> logger, IMapper mapper, IEndpointNameFormatter formatter)
        {
            this.logger = logger;
            this.mapper = mapper;

            InstanceState(x => x.CurrentState, StepServiceAddress);

            Event(() => ServicesAddressRequest, x => x.CorrelateById(context => context.Message.CorrelationId));

            Event(() => ServicesAddressResponse, x => x.CorrelateById(context => context.Message.CorrelationId));

            Event(() => OrderStartRequest, e =>
            {
                e.CorrelateById(context => context.Message.CorrelationId);

                e.OnMissingInstance(m =>
                {
                    return m.ExecuteAsync(x => x.RespondAsync<IOrderStartResponseMessage>(new { Error = "Cannot find this request" }));
                });
            });

            Event(() => OrdersStartRequest, e =>
            {
                e.CorrelateById(context => context.Message.CorrelationId);

                e.OnMissingInstance(m =>
                {
                    return m.ExecuteAsync(x => x.RespondAsync<IOrdersResponseMessage>(new { Error = "Cannot find this request(Previous step might be ended with error)" }));
                });
            });

            Event(() => Expired, x => x.CorrelateById(context => context.Message.CorrelationId));

            Schedule(() => ProcessExpired, x => x.ExpirationTokenId, x =>
            {
                x.Delay = TimeSpan.FromSeconds(Domain.Constants.OrderTimeoutRequestSecs);
            });

            Request(() => SendOrderDocuments);
            Request(() => SendOrders);


            Initially(
                When(ServicesAddressRequest)
                .Schedule(ProcessExpired, context => context.Init<IExpired>(new { context.Instance.CorrelationId, context.Instance.ExpirationTokenId }))
                .Then(x => // save the auth token for using when we need the user
                {
                    x.Instance.AuthToken = x.Data.OperationContext.Data.Authorization;
                })
                .TransitionTo(StepServiceAddress));

            During(StepServiceAddress,
                When(ServicesAddressResponse)
               .Then(x => // save the servicess address id response for using when we need it
               {
                   if (x.Data.ServiceAddresses != null && x.Data.ServiceAddresses.Count > 0 && !string.IsNullOrEmpty(x.Data.ServiceAddresses[0].addressId))
                   {
                       x.Instance.ServicessAddressId = x.Data.ServiceAddresses[0].addressId;
                   }
               }),

               When(OrderStartRequest)
               .Then(context =>
               {
                   if (!string.IsNullOrEmpty(context.Instance.AuthToken))
                   {
                       this.logger.LogInformation($"booking by: {EasyPrincipal.FromToken(context.Instance.AuthToken).Identity.Name}");
                   }
               })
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
               }))
               .TransitionTo(SendOrderDocuments.Pending));

            During(Accepted,
                        When(OrdersStartRequest)
                         .Then(context =>
                         {
                             if (!string.IsNullOrEmpty(context.Instance.AuthToken))
                             {
                                 this.logger.LogInformation($"booking by: {EasyPrincipal.FromToken(context.Instance.AuthToken).Identity.Name}");
                             }
                         })
                         .Then(context =>
                         {
                             if (!context.TryGetPayload(out SagaConsumeContext<OrderState, IOrdersRequestMessage> payload))
                             {
                                 throw new Exception("Unable to retrieve required payload for callback data.");
                             }

                             context.Instance.RequestId = payload.RequestId;
                             context.Instance.ResponseAddress = payload.ResponseAddress;

                         })
                         .Request(SendOrders, x => x.Init<IOrdersRequest>(new
                         {
                             CorrelationId = x.Instance.CorrelationId,
                             OperationContext = x.Data.OperationContext
                         }))
                         .TransitionTo(SendOrders.Pending));

            During(SendOrderDocuments.Pending,
                When(SendOrderDocuments.Completed)
                .ThenAsync(async context =>
                {
                    for (int i = 0; i < context.Data.Items.Length; i++)
                    {
                        var pdfBytes = await context.Data.Items[i].Pdf.Value;
                        string fileName = context.Data.Items[i].FileName;
                        context.Instance.Pdfs.Add(pdfBytes);
                        context.Instance.PdfFileNames.Add(fileName);
                    }

                    var endpoint = await context.GetSendEndpoint(context.Instance.ResponseAddress);
                    await endpoint.Send<IOrderStartResponseMessage>(new
                    {
                        context.Instance.Pdfs,
                        context.Instance.PdfFileNames
                    }, r => r.RequestId = context.Instance.RequestId);
                })
                .TransitionTo(Accepted),
            //.Finalize(),

            When(SendOrderDocuments.Faulted)
            .ThenAsync(async context =>
            {
                var endpoint = await context.GetSendEndpoint(context.Instance.ResponseAddress);
                await endpoint.Send<IOrderStartResponseMessage>(new
                {
                    Error = context.Data.Exceptions.FirstOrDefault()?.Message
                }, r => r.RequestId = context.Instance.RequestId);
            })
            //.TransitionTo(Canceled),
            .Finalize());

            During(SendOrders.Pending,
                When(SendOrders.Completed)
               .ThenAsync(async context =>
               {
                   var endpoint = await context.GetSendEndpoint(context.Instance.ResponseAddress);
                   await endpoint.Send<IOrdersResponseMessage>(new
                   {
                       OrdersIds = context.Data.OrdersIds
                   }, r => r.RequestId = context.Instance.RequestId);
               }).Finalize(),

              When(SendOrders.Faulted)
              .ThenAsync(async context =>
              {
                  var endpoint = await context.GetSendEndpoint(context.Instance.ResponseAddress);
                  await endpoint.Send<IOrdersResponseMessage>(new
                  {
                      Error = context.Data.Exceptions.FirstOrDefault()?.Message
                  }, r => r.RequestId = context.Instance.RequestId);
              })
              .Finalize());


            DuringAny(
              When(Expired)
                   .Then(x =>
                   {
                       logger.LogWarning("timeout!!!!!" + x.Data.CorrelationId);
                   })
                   .Finalize());

            SetCompletedWhenFinalized();
        }

        public State StepServiceAddress { get; private set; }
        public State Accepted { get; private set; }

        public Event<IServicesAddressRequest> ServicesAddressRequest { get; private set; }

        public Event<IServicesAddressResponse> ServicesAddressResponse { get; private set; }

        public Event<IOrderStartRequestMessage> OrderStartRequest { get; private set; }

        public Event<IExpired> Expired { get; private set; }

        public Schedule<OrderState, IExpired> ProcessExpired { get; private set; }

        public Request<OrderState, ISendOrderDocumentsRequest, ISendOrderDocumentsResponse> SendOrderDocuments { get; private set; }

        public Request<OrderState, IOrdersRequest, IOrdersResponse> SendOrders { get; private set; }
        public Event<IOrdersRequestMessage> OrdersStartRequest { get; private set; }
    }
}
