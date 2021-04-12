namespace Light.Easy.Web.Store.Messaging
{
    using Automatonymous;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Dsl.Domain;
    using Light.Easy.Unity.Domain;
    using Light.Easy.Web.Cable.Domain.Request;
    using MassTransit;
    using System;
    using System.Net.Http;
    using System.Net.Http.Json;
    using static Light.Easy.Domain.Common.Constants;

    public interface IAvailabilityRequest
    {
        string City { get; }

        string Zip { get; }

        string Street { get; }

        string Brand { get; }

        string CallbackUrl { get; }
    }

    public class AvailabilityState : SagaStateMachineInstance
    {
        public int CurrentState { get; set; }

        public Guid CorrelationId { get; set; }

        public string City { get; set; }

        public string Zip { get; set; }

        public string Street { get; set; }

        public string Brand { get; set; }

        public string CallbackUrl { get; set; }
    }

    public class AvailabilityStateMachine : MassTransitStateMachine<AvailabilityState>
    {
        public AvailabilityStateMachine()
        {
            Event(() => AvailabilityRequest, e => e
                .CorrelateBy((instance, context) => instance.Brand == context.Message.Brand && instance.CallbackUrl == context.Message.CallbackUrl)
                .SelectId(x => Guid.NewGuid()));

            Event(() => this.AvailibilityDone, x => x.CorrelateById(m => m.Message.CorrelationId));

            InstanceState(x => x.CurrentState, this.Submitted, this.Done);

            this.Initially(
             When(AvailabilityRequest)
                .Then(x =>
                {
                    x.Instance.Brand = x.Data.Brand;
                    x.Instance.CallbackUrl = x.Data.CallbackUrl;
                    x.Instance.City = x.Data.City;
                    x.Instance.Zip = x.Data.Zip;
                    x.Instance.Street = x.Data.Street;
                })
                .If(c => c.Instance.Brand == BrandKeys.Unity, c => c.PublishAsync(context => context.Init<IAvailabilityUnityRequest>(new { context.Instance.CorrelationId, context.Data.City, context.Data.Zip, context.Data.Street, context.Data.Brand, context.Data.CallbackUrl })))
                .If(c => c.Instance.Brand == BrandKeys.Cable, c => c.PublishAsync(context => context.Init<IAvailabilityCableRequest>(new { context.Instance.CorrelationId, context.Data.City, context.Data.Zip, context.Data.Street, context.Data.Brand, context.Data.CallbackUrl })))
                .If(c => c.Instance.Brand == BrandKeys.Dsl, c => c.PublishAsync(context => context.Init<IAvailabilityDslRequest>(new { context.Instance.CorrelationId, context.Data.City, context.Data.Zip, context.Data.Street, context.Data.Brand, context.Data.CallbackUrl })))
                .TransitionTo(Submitted));

            During(Submitted,
               When(AvailibilityDone)
                .Then(x =>
                {
                    using HttpClient client = new HttpClient();
                    client.PostAsync(x.Instance.CallbackUrl, JsonContent.Create(x.Data.Data));
                })
                .TransitionTo(Done));

            During(Done,
                Ignore(AvailabilityRequest));
        }

        public State Submitted { get; private set; }
        public State Done { get; private set; }

        public Event<IAvailabilityRequest> AvailabilityRequest { get; private set; }
        public Event<IAvailibilityDone> AvailibilityDone { get; private set; }
    }
}
