namespace Light.Easy.Cable.Web.Messaging.Sagas
{
    using AutoMapper;
    using Automatonymous;
    using Light.Easy.Cable.Web.Messaging.Consumers;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using MassTransit.Saga;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    //public class ProcessOrderConsumer : IConsumer<ISendOrderDocumentsRequest>
    //{
    //    public async Task Consume(ConsumeContext<ISendOrderDocumentsRequest> context)
    //    {
    //        await context.RespondAsync<IOrderSendRejectedResponse>(new
    //        {
    //            context.Message.CorrelationId,
    //            Error = "result.Error.Detail.Text"
    //        });
    //    }
    //}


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

            InstanceState(x => x.CurrentState, Started, Completed);

            Event(() => ServicesAddressRequest, x => x.CorrelateById(context => context.Message.CorrelationId));
            Event(() => ServicesAddressResponse, x => x.CorrelateById(context => context.Message.CorrelationId));

            Event(() => OrderStartRequest, x => x.CorrelateById(context => context.Message.CorrelationId));

            Schedule(() => this.ProcessExpired, x => x.ExpirationTokenId, x =>
            {
                x.Delay = TimeSpan.FromSeconds(Domain.Constants.OrderTimeoutRequestSecs);
            });

            //Request(() => SendOrderDocuments, x => x.RequestId, x =>
            //{
            //    var endpoint = formatter.Consumer<SendOrderDocumentsRequest>();

            //    x.ServiceAddress = new Uri($"queue:{endpoint}");
            //    x.Timeout = TimeSpan.FromSeconds(10);
            //});

            Request(() => SendOrderDocuments, order => order.RequestId, config =>
            {
                config.Timeout = TimeSpan.Zero;
            });
            // Event(() => FulfillOrderFaulted, x => x.CorrelateById(m => m.Message.Message.CorrelationId).SelectId(m => m.Message.Message.CorrelationId));

            Initially(
                When(this.ServicesAddressRequest)
                .Then(x => // save the auth token for using when we need the user
                {
                    x.Instance.AuthToken = x.Data.OperationContext.Data.Authorization;
                }),
                When(this.ServicesAddressResponse)
                .Then(x => // save the servicess address id response for using when we need it
                {
                    if (x.Data.ServiceAddresses != null && x.Data.ServiceAddresses.Count > 0 && !string.IsNullOrEmpty(x.Data.ServiceAddresses[0].addressId))
                    {
                        x.Instance.ServicessAddressId = x.Data.ServiceAddresses[0].addressId;
                    }
                }),
                When(this.OrderStartRequest)
                .Then(x => this.logger.LogInformation($"booking by: {EasyPrincipal.FromToken(x.Instance.AuthToken).Identity.Name}"))
                .Then(context =>
                {
                    context.Instance.CorrelationId = context.Data.CorrelationId;
                    if (!context.TryGetPayload(out SagaConsumeContext<OrderState, IOrderStartRequestMessage> payload))
                        throw new Exception("Unable to retrieve required payload for callback data.");

                    context.Instance.RequestId = payload.RequestId;
                    context.Instance.ResponseAddress = payload.ResponseAddress;
                })
                .Request(SendOrderDocuments, x => x.Init<ISendOrderDocumentsRequest>(new
                {
                    CorrelationId = x.Instance.CorrelationId,
                    Context = x.Data.OperationContext
                }))
                //.PublishAsync(x => x.Init<ISendOrderDocumentsRequest>(new
                //{
                //    CorrelationId = x.Instance.CorrelationId,
                //    Context = x.Data.OperationContext
                //}))

                //.ThenAsync(async context =>
                //{
                //    var endpoint = await context.GetSendEndpoint(context.Instance.ResponseAddress);
                //    //await endpoint.Send(new OrderCancelled(context.Instance.OrderId, "Faulted"), r => r.RequestId = context.Instance.RequestId);
                //    await endpoint.Send(x =>
                //        //new OrderCancelled(context.Instance.OrderId, "Faulted")

                //        x.Init<ISendOrderDocumentsRequest>(new
                //        {
                //            CorrelationId = x.Instance.CorrelationId,
                //            Context = x.Data.OperationContext
                //        }), r => r.RequestId = context.Instance.RequestId);
                //})
                // .Then(async x => await this.brandService.InitiateAsync(x.Data.OperationContext.Unwrap()))
                //.Then(x => { }) // TODO
                .TransitionTo(SendOrderDocuments.Pending));


            //.ThenAsync(async context =>
            //{
            //}),
            //.RespondAsync(context => context.Init<IOrderSendRejectedResponse>(new
            //{
            //    CorrelationId = context.Instance.CorrelationId,
            //    Error = "context.Data.Exceptions.FirstOrDefault()?.Message"
            //}))
            //.ThenAsync(async context =>
            //{
            //    var endpoint = await context.GetSendEndpoint(context.Instance.ResponseAddress);
            //    await endpoint.Send(context.Instance, r => r.RequestId = context.Instance.RequestId);
            //}));

            //During(this.Started,
            During(SendOrderDocuments.Pending,
               When(SendOrderDocuments.Completed)
                .TransitionTo(Completed)
                .ThenAsync(async context =>
                {
                    var endpoint = await context.GetSendEndpoint(context.Instance.ResponseAddress);
                    await endpoint.Send(context.Instance, r => r.RequestId = context.Instance.RequestId);
                }),
                When(SendOrderDocuments.Faulted)
               .TransitionTo(Rejected)
                   .RespondAsync(context => context.Init<IOrderSendRejectedResponse>(new
                   {
                       CorrelationId = context.Instance.CorrelationId,
                       Error = context.Data.Exceptions.FirstOrDefault()?.Message
                   }
                )),
                //.ThenAsync(async context =>
                //{
                //    var endpoint = await context.GetSendEndpoint(context.Instance.ResponseAddress);
                //    await endpoint.Send(new OrderSendRejectedResponse(context.Instance., "Faulted"), r => r.RequestId = context.Instance.RequestId);
                //}),
                //.ThenAsync(async context =>
                //{
                //    var endpoint = await context.GetSendEndpoint(context.Instance.ResponseAddress);
                //    await endpoint.Send(context.Instance, r => r.RequestId = context.Instance.RequestId);
                //})
                When(this.PdfRecieved)
                .Then(async x =>
                {
                    for (int i = 0; i < x.Data.Items.Length; i++)
                    {
                        var pdfBytes = await x.Data.Items[i].Pdf.Value;
                        string fileName = x.Data.Items[i].FileName;
                        x.Instance.Pdfs.Add(pdfBytes);
                        x.Instance.PdfFileNames.Add(fileName);
                    }
                }));

            DuringAny(
              When(this.Expired)
                   .Then(x =>
                   {
                       logger.LogWarning("timeout!!!!!" + x.Data.CorrelationId);
                   })
                   .Finalize());

            SetCompletedWhenFinalized();
        }

        public State Started { get; private set; }
        public State Completed { get; private set; }
        public State Rejected { get; private set; }
        public Event<IServicesAddressRequest> ServicesAddressRequest { get; private set; }

        public Event<IServicesAddressResponse> ServicesAddressResponse { get; private set; }

        public Event<IOrderStartRequestMessage> OrderStartRequest { get; private set; }

        public Event<IExpired> Expired { get; private set; }

        public Event<ISendOrderDocumentsResponse> PdfRecieved { get; private set; }

        public Schedule<OrderState, IExpired> ProcessExpired { get; private set; }
        public Request<OrderState, ISendOrderDocumentsRequest, IOrderSendRejectedResponse,IOrderSendResponse> SendOrderDocuments { get; private set; }
        //public Event<Fault<ISendOrderDocumentsRequest>> FulfillOrderFaulted { get; private set; }
    }
}
