namespace Light.Easy.Gateway.Api.Messaging.Sagas
{
    using System;
    using System.IO;
    using Automatonymous;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Gateway.Domain.Address.Messages;
    using MassTransit;
    using MassTransit.Saga;
    using static Light.Easy.Domain.Common.Constants;
    using System.Reflection;
    using System.Linq;
    using Newtonsoft.Json;
    using Light.Easy.Gateway.Api.Hubs;
    using Microsoft.AspNetCore.SignalR;
    using Light.Easy.Domain.Common.Enums;

    public class CheckAvailabilityState : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public int CurrentState { get; set; }

        public Guid? RequestId { get; set; }

        public Uri ResponseAddress { get; set; }

        public CheckAvailabilityRequest GatewayRequest { get; set; }
    }


    public class CheckAvailabilityStateMachine : MassTransitStateMachine<CheckAvailabilityState>
    {
        private readonly IHubContext<PortalHub> portalHub;

        public CheckAvailabilityStateMachine(IHubContext<PortalHub> portalHub)
        {
            this.portalHub = portalHub;
            this.InstanceState(x => x.CurrentState);

            this.Event(() => this.StartSagaEvent, x => x.CorrelateById(context => context.Message.CorrelationId));
            this.Event(() => this.ResponseReceivedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));
            this.Event(() => this.AllResponsesReceivedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));

            this.Initially(
             this.When(this.StartSagaEvent)
                 .Then(async context =>
                 {
                     this.AvailabilityFinal = new CheckAvailabilityResponse();
                     this.AvailabilityFinal.Brands = new System.Collections.Generic.List<AvailabilityCombinedBrand>();

                     var messageKabel = new KabelAvailabilityRequestSAGA() { AddressId = context.Data.Address.AddressId, CorrelationId = context.Instance.CorrelationId };
                     await context.Publish(messageKabel);
                     var kabel = new AvailabilityCombinedBrand() { Status = ERequestStatus.Running, Key = BrandKeys.Cable };
                     this.AvailabilityFinal.Brands.Add(kabel);

                     var messageTivano = new TivanoAvailabilityRequestSAGA()
                     {
                         Address = new Address()
                         {
                             Zip = context.Data.Address.Zip,
                             City = context.Data.Address.City,
                             Street = context.Data.Address.Street,
                             Nr = context.Data.Address.Nr,
                             Void = context.Data.Address.Void
                         },
                         CorrelationId = context.Instance.CorrelationId
                     };
                     await context.Publish(messageTivano);
                     var tivano = new AvailabilityCombinedBrand() { Status = ERequestStatus.Running, Key = BrandKeys.Tivano };
                     this.AvailabilityFinal.Brands.Add(tivano);

                     //var messageDSL = new DslAvailabilityRequestSAGA()
                     //{
                     //    Address = new Address()
                     //    {
                     //        Zip = context.Data.Address.Zip,
                     //        City = context.Data.Address.City,
                     //        Street = context.Data.Address.Street,
                     //        Nr = context.Data.Address.Nr,
                     //        Void = context.Data.Address.Void
                     //    },
                     //    CorrelationId = context.Instance.CorrelationId
                     //};

                     //await context.Publish(messageDSL);
                     //var dsl = new AvailabilityCombinedBrand() { Status = EAvailabilityRequestStatus.Running, Key = BrandKeys.Dsl };
                     //this.AvailabilityFinal.Brands.Add(dsl);

                     if (!context.TryGetPayload(out SagaConsumeContext<CheckAvailabilityState, CheckAvailabilityRequest> payload))
                     {
                         throw new Exception("Unable to retrieve required payload for callback data.");
                     }

                     context.Instance.RequestId = payload.RequestId;
                     context.Instance.ResponseAddress = payload.ResponseAddress;

                 })
                 .TransitionTo(this.CheckingResponses));

            this.During(
                this.CheckingResponses,
                this.When(
                     this.ResponseReceivedEvent)
                     .Then(context =>
                     {
                         var index = this.AvailabilityFinal.Brands.FindIndex(x => x.Key == context.Data.Microservice);
                       
                         if (index > -1)
                         {
                             this.AvailabilityFinal.Brands[index] = JsonConvert.DeserializeObject<AvailabilityCombinedBrand>(context.Data.ResponseData.ToString());
                             //keep very important will notify the ui
                             //this.portalHub.Clients.All.SendAsync("SendAvailabilityResponse", this.AvailabilityFinal);
                         }
                     })
                     .If(
                        x =>
                      this.AvailabilityFinal.Brands.Count(b => b.Status != ERequestStatus.Running) == 2, v => v.TransitionTo(this.SagaCompleted)));
            //this.AvailabilityFinal.Brands.Any(b => b.Status == EAvailabilityRequestStatus.Done), v => v.TransitionTo(this.SagaCompleted)));

            this.During(
              this.SagaCompleted,
              this.When(this.SagaCompleted.Enter).Then(async x =>
              {
                  var endpoint = await x.GetSendEndpoint(x.Instance.ResponseAddress);
                  await endpoint.Send(
                   this.AvailabilityFinal,
                   r => r.RequestId = x.Instance.RequestId);
              })
              .Finalize());

            this.SetCompletedWhenFinalized();
        }

        public State RequestsSent { get; private set; }

        //public State DslResponseReceived { get; private set; }

        //public State KabelResponseReceived { get; private set; }

        //public State TivanoResponseReceived { get; private set; }

        public State CheckingResponses { get; private set; }

        public State SagaCompleted { get; private set; }

        public Event<CheckAvailabilityRequest> StartSagaEvent { get; private set; }

        public Event<AvailabilityGetSingleResponse> ResponseReceivedEvent { get; private set; }

        public Event<AllResponsesReceived> AllResponsesReceivedEvent { get; private set; }

        private CheckAvailabilityResponse AvailabilityFinal { get; set; }

        public class AllResponsesReceived
        {
            public Guid CorrelationId { get; set; }
        }
    }
}
