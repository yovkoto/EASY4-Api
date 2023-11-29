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
        public CheckAvailabilityStateMachine()
        {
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

                     var message = new KabelAvailabilityRequestSAGA() { AddressId = context.Data.Address.AddressId };
                     await context.Publish(message);
                     var kabel = new AvailabilityCombinedBrand() { Status = EAvailabilityRequestStatus.Running };
                     this.AvailabilityFinal.Brands.Add(kabel);

                 })
                 .TransitionTo(this.CheckingResponses));

            this.During(
                this.CheckingResponses,
                this.When(
                     this.ResponseReceivedEvent)
                     .Then(context =>
                     {
                         if (context.Data.Microservice == BrandKeys.Cable)
                         {
                             //1. publish the response to the external consumer
                             //2. save the current response to the final object
                             this.AvailabilityFinal.Brands.Add((AvailabilityCombinedBrand)context.Data.ResponseData);
                         }
                         else if (context.Data.Microservice == BrandKeys.Dsl)
                         {

                         }
                         else if (context.Data.Microservice == BrandKeys.Tivano)
                         {

                         }
                     })
                     .If(
                        x =>
                      //this.AvailabilityFinal.Brands.Any(b => b.Status != EAvailabilityRequestStatus.Running), v => v.TransitionTo(this.SagaCompleted)));
                      this.AvailabilityFinal.Brands.Any(b => b.Status == EAvailabilityRequestStatus.Done), v => v.TransitionTo(this.SagaCompleted)));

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
