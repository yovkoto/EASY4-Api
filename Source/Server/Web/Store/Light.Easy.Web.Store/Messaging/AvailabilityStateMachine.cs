namespace Light.Easy.Web.Store.Messaging
{
    using Automatonymous;
    using Automatonymous.Binders;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Dsl.Domain;
    using Light.Easy.Unity.Domain;
    using Light.Easy.Cable.Domain.Request;
    using MassTransit;
    using Microsoft.Extensions.Logging;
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

    public interface IExpired
    {
        Guid CorrelationId { get; set; }
    }

    public class AvailabilityState : SagaStateMachineInstance
    {
        public string CurrentState { get; set; }

        public Guid CorrelationId { get; set; }

        public string City { get; set; }

        public string Zip { get; set; }

        public string Street { get; set; }

        public string Brand { get; set; }

        public string CallbackUrl { get; set; }

        public Guid? TimeoutTokenId { get; set; }
    }

    public class AvailabilityStateMachine : MassTransitStateMachine<AvailabilityState>
    {
        public AvailabilityStateMachine(ILogger<AvailabilityStateMachine> logger)
        {
            InstanceState(x => x.CurrentState);

            Event(() => AvailabilityRequest, e => e
                .CorrelateBy((instance, context) => instance.Brand == context.Message.Brand && instance.CallbackUrl == context.Message.CallbackUrl)
                .SelectId(x => Guid.NewGuid()));

            Event(() => this.AvailibilityDone, x => x.CorrelateById(m => m.Message.CorrelationId));

            Schedule(() => this.RequestExpired, x => x.TimeoutTokenId, x =>
            {
                x.Delay = TimeSpan.FromMilliseconds(60 * 1000);
                x.Received = r => r.CorrelateById(context => context.Message.CorrelationId);
            });

            Initially(
                When(AvailabilityRequest)
                    .Then(x =>
                    {
                        logger.LogInformation($"Start availibility request ({x.Instance.CorrelationId}): {x.Data.Brand} -> {x.Data.City}, {x.Data.Zip}, {x.Data.Street} => {x.Data.CallbackUrl}");
                        x.Instance.Brand = x.Data.Brand;
                        x.Instance.CallbackUrl = x.Data.CallbackUrl;
                        x.Instance.City = x.Data.City;
                        x.Instance.Zip = x.Data.Zip;
                        x.Instance.Street = x.Data.Street;
                    })
                .Schedule(RequestExpired, context => context.Init<IExpired>(new { context.Instance.CorrelationId }))
                .If(c => c.Instance.Brand == BrandKeys.Unity, c => c.AvailabilityRequest<IAvailabilityUnityRequest>())
                .If(c => c.Instance.Brand == BrandKeys.Cable, c => c.AvailabilityRequest<IAvailabilityCableRequest>())
                .If(c => c.Instance.Brand == BrandKeys.Dsl, c => c.AvailabilityRequest<IAvailabilityDslRequest>())
                .TransitionTo(Submitted));

            During(Submitted,
               When(RequestExpired.Received).Then(x => logger.LogWarning($"Availibility request Expired: {x.Data.CorrelationId}")).Finalize(),
               When(AvailibilityDone)
                // .Unschedule(RequestExpired) // not working in azure service bus => 
                .Then(async x =>
                {
                    using HttpClient client = new HttpClient();
                    await client.PostAsync(x.Instance.CallbackUrl, JsonContent.Create(x.Data.Data));
                    logger.LogInformation($"Finished availibility request ({x.Data.CorrelationId}): {x.Data.Data?.Products?.Count} products");
                })
                .Finalize());

            SetCompletedWhenFinalized();
        }

        public State Submitted { get; private set; }

        public Schedule<AvailabilityState, IExpired> RequestExpired { get; private set; }

        public Event<IAvailabilityRequest> AvailabilityRequest { get; private set; }
        public Event<IAvailibilityDone> AvailibilityDone { get; private set; }
    }

    public static class AvailabilityRequestExtension
    {
        public static EventActivityBinder<AvailabilityState, IAvailabilityRequest> AvailabilityRequest<T>(this EventActivityBinder<AvailabilityState, IAvailabilityRequest> binder)
            where T : class
            => binder.PublishAsync(context =>
                context.Init<T>(new
                {
                    context.Instance.CorrelationId,
                    context.Data.City,
                    context.Data.Zip,
                    context.Data.Street,
                    context.Data.Brand,
                    context.Data.CallbackUrl
                }));
    }
}
