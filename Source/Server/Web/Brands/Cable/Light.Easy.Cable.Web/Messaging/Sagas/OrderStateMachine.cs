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
    }


    public class OrderStateMachine : MassTransitStateMachine<OrderState>
    {
        private readonly ILogger logger;
        private readonly IMapper mapper;

        public OrderStateMachine(ILogger<OrderStateMachine> logger, IMapper mapper)
        {
            this.logger = logger;
            this.mapper = mapper;

            InstanceState(x => x.CurrentState, Started);

            Event(() => ServicesAddressRequest, x => x.CorrelateById(context => context.Message.CorrelationId));
            Event(() => ServicesAddressResponse, x => x.CorrelateById(context => context.Message.CorrelationId));

            Event(() => OrderStartRequest, x => x.CorrelateById(context => context.Message.CorrelationId));

            Schedule(() => this.ProcessExpired, x => x.ExpirationTokenId, x =>
            {
                x.Delay = TimeSpan.FromSeconds(Domain.Constants.OrderTimeoutRequestSecs);
            });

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
                .PublishAsync(x => x.Init<ISendOrderDocumentsRequest>(new
                {
                    CorrelationId = x.Instance.CorrelationId,
                    Context = x.Data.OperationContext
                }))
                // .Then(async x => await this.brandService.InitiateAsync(x.Data.OperationContext.Unwrap()))
                .Then(x => { }) // TODO
                .TransitionTo(Started));

            During(this.Started, When(this.PdfRecieved)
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

        public Event<IServicesAddressRequest> ServicesAddressRequest { get; private set; }

        public Event<IServicesAddressResponse> ServicesAddressResponse { get; private set; }

        public Event<IOrderStartRequestMessage> OrderStartRequest { get; private set; }

        public Event<IExpired> Expired { get; private set; }

        public Event<ISendOrderDocumentsResponse> PdfRecieved { get; private set; }

        public Schedule<OrderState, IExpired> ProcessExpired { get; private set; }
    }
}
