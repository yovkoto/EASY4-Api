/*
namespace Light.Easy.Cable.Web.Messaging.Sagas
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class OrderState : SagaStateMachineInstance, ISagaVersion
    {
        public OrderState()
        {
            // this.Pdfs = new List<byte[]>();
            // this.PdfFileNames = new List<string>();
        }

        public int CurrentState { get; set; }

        public Guid CorrelationId { get; set; }

        public Guid? ExpirationTokenId { get; set; }

        public string AuthToken { get; internal set; }

        public OperationContextTyped<ProcessDTO> OperationContext { get; internal set; }

        // public List<byte[]> Pdfs { get; set; }

        // public List<string> PdfFileNames { get; set; }
        public int Version { get; set; }

        public Uri ResponseAddress { get; set; }

        public Guid? RequestId { get; set; }

        public OrderResponse OrdersIds { get; set; }
    }

    public class OrderStateMachine : MassTransitStateMachine<OrderState>
    {
        private readonly ILogger logger;

        public OrderStateMachine(ILogger<OrderStateMachine> logger)
        {
            this.logger = logger;

            this.InstanceState(x => x.CurrentState);

            this.Event(() => this.OrderStartRequest, e =>
            {
                e.CorrelateById(context => context.Message.CorrelationId);

                e.OnMissingInstance(m =>
                {
                    return m.ExecuteAsync(x => x.RespondAsync<IOrderStartResponseMessage>(new { Error = "Cannot find this request" }));
                });
            });

            this.Event(() => this.OrdersStartRequest, e =>
            {
                e.CorrelateById(context => context.Message.CorrelationId);

                e.OnMissingInstance(m =>
                {
                    return m.ExecuteAsync(x => x.RespondAsync<IOrdersResponseMessage>(new { Error = "Cannot find this request(Previous step might be ended with error)" }));
                });
            });

            this.Event(() => this.Expired, x => x.CorrelateById(context => context.Message.CorrelationId));

            this.Schedule(() => this.ProcessExpired, x => x.ExpirationTokenId, x =>
            {
                x.Delay = TimeSpan.FromSeconds(Domain.Constants.OrderTimeoutRequestSecs);
            });

            this.Request(() => this.SendOrderDocuments);

            this.Request(() => this.SendOrders);

            this.Initially(
               this.When(this.OrderStartRequest)
                .Schedule(this.ProcessExpired, context => context.Init<IExpired>(new { context.Saga.CorrelationId, context.Saga.ExpirationTokenId }))
                .Then(x => // save the auth token for using when we need the user
                {
                    x.Saga.AuthToken = x.Message.OperationContext.Data.Authorization;
                })
               .Then(context =>
               {
                   if (!string.IsNullOrEmpty(context.Saga.AuthToken))
                   {
                       this.logger.LogInformation($"booking by: {EasyPrincipal.FromToken(context.Saga.AuthToken).Identity.Name}");
                   }
               })
               .Then(context =>
               {
                   if (!context.TryGetPayload(out SagaConsumeContext<OrderState, IOrderStartRequestMessage> payload))
                   {
                       throw new Exception("Unable to retrieve required payload for callback data.");
                   }

                   context.Saga.RequestId = payload.RequestId;
                   context.Saga.ResponseAddress = payload.ResponseAddress;
               })
               .Request(this.SendOrderDocuments, x => x.Init<ISendOrderDocumentsRequest>(new
               {
                   x.Saga.CorrelationId,
                   Context = x.Message.OperationContext
               }))
               .TransitionTo(this.SendOrderDocuments.Pending));

            this.During(
                this.SendOrderDocuments.Pending,
                this.When(this.SendOrderDocuments.Completed)
                .ThenAsync(async context =>
                {
                    var endpoint = await context.GetSendEndpoint(context.Saga.ResponseAddress);
                    List<OrderStartResponseMessage> respList = new List<OrderStartResponseMessage>();
                    for (int i = 0; i < context.Message.Items.Length; i++)
                    {
                        var orm = new OrderStartResponseMessage();
                        orm.Pdf = context.Message.Items[i].Pdf;
                        orm.FileName = context.Message.Items[i].FileName;
                        respList.Add(orm);
                    }

                    await endpoint.Send<IOrderStartResponseMessage>(
                        new
                        {
                            Items = respList.ToArray()
                        }, r => r.RequestId = context.Saga.RequestId);
                })

                 // .TransitionTo(Initiated)
                 .Finalize(),
                this.When(this.SendOrderDocuments.Faulted)
                .ThenAsync(async context =>
                {
                    var endpoint = await context.GetSendEndpoint(context.Saga.ResponseAddress);
                    await endpoint.Send<IOrderStartResponseMessage>(
                        new
                        {
                            Error = context.Message.Exceptions.FirstOrDefault()?.Message
                        }, r => r.RequestId = context.Saga.RequestId);
                })
                .Finalize());

            // During(Initiated,
            this.Initially(
                this.When(this.OrdersStartRequest)
                .Schedule(this.ProcessExpired, context => context.Init<IExpired>(new { context.Saga.CorrelationId, context.Saga.ExpirationTokenId }))
                .Then(x => // save the auth token for using when we need the user
                {
                    x.Saga.AuthToken = x.Message.OperationContext.Data.Authorization;
                })
                .Then(context =>
                {
                    if (!string.IsNullOrEmpty(context.Saga.AuthToken))
                    {
                        this.logger.LogInformation($"confirm by: {EasyPrincipal.FromToken(context.Saga.AuthToken).Identity.Name}");
                    }
                })
                .Then(context =>
                {
                    if (!context.TryGetPayload(out SagaConsumeContext<OrderState, IOrdersRequestMessage> payload))
                    {
                        throw new Exception("Unable to retrieve required payload for callback data.");
                    }

                    context.Saga.RequestId = payload.RequestId;
                    context.Saga.ResponseAddress = payload.ResponseAddress;
                })
                .Request(this.SendOrders, x => x.Init<IOrdersRequest>(new
                {
                    CorrelationId = x.Saga.CorrelationId,
                    OperationContext = x.Message.OperationContext
                }))
                .TransitionTo(this.SendOrders.Pending));

            this.During(
                this.SendOrders.Pending,
                this.When(this.SendOrders.Completed)
                .ThenAsync(async context =>
                {
                    var endpoint = await context.GetSendEndpoint(context.Saga.ResponseAddress);
                    await endpoint.Send<IOrdersResponseMessage>(
                        new
                        {
                            OrdersIds = context.Message.OrdersIds
                        }, r => r.RequestId = context.Saga.RequestId);
                }).Finalize(),
                this.When(this.SendOrders.Faulted)
                .ThenAsync(async context =>
                {
                    var endpoint = await context.GetSendEndpoint(context.Saga.ResponseAddress);
                    await endpoint.Send<IOrdersResponseMessage>(
                        new
                        {
                            Error = context.Message.Exceptions.FirstOrDefault()?.Message
                        }, r => r.RequestId = context.Saga.RequestId);
                })
                .Finalize());

            this.DuringAny(
              this.When(this.Expired)
                   .Then(x =>
                   {
                       logger.LogWarning("timeout cable order!!!!!" + x.Message.CorrelationId);
                   })
                   .Finalize());

            this.SetCompletedWhenFinalized();
        }

        public State Initiated { get; private set; }

        // public State Confirmed { get; private set; }
        public Event<IOrderStartRequestMessage> OrderStartRequest { get; private set; }

        public Event<IExpired> Expired { get; private set; }

        public Schedule<OrderState, IExpired> ProcessExpired { get; private set; }

        public Request<OrderState, ISendOrderDocumentsRequest, ISendOrderDocumentsResponse> SendOrderDocuments { get; private set; }

        public Request<OrderState, IOrdersRequest, IOrdersResponse> SendOrders { get; private set; }

        public Event<IOrdersRequestMessage> OrdersStartRequest { get; private set; }
    }
}
*/