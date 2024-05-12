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
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Gateway.Api.Messaging.Activity;
    using Microsoft.Extensions.Logging;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Messaging.Requests;
    using MongoDB.Bson.Serialization.Attributes;
    using Light.Easy.Domain.Messaging.State;
    using Light.Easy.Domain.Messaging.Tools;

    public class AvailabilityState : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public int CurrentState { get; set; }

        public Guid? RequestId { get; set; }

        public Guid? ExpirationId { get; set; }

        public Guid OperationId { get; set; }

        public EasyPrincipal Principal { get; set; }

        public string Token { get; set; }

        public OperationReaction Reaction { get; set; }

        public AvailabilityResponse Response { get; set; }
    }

    public class AvailabilityStateMachine : MassTransitStateMachine<AvailabilityState>
    {
        private readonly ILogger<AvailabilityStateMachine> logger;

        public AvailabilityStateMachine(
            ILogger<AvailabilityStateMachine> logger)
        {
            this.logger = logger;

            this.InstanceState(x => x.CurrentState);

            this.Event(() => this.RequestEvent, x => x.CorrelateById(context => context.Message.CorrelationId));

            this.Event(() => this.ResponseEvent, x => x.CorrelateById(context => context.Message.CorrelationId));

            this.Event(() => this.DoneEvent, x => x.CorrelateById(context => context.Message.CorrelationId));

            this.Schedule(() => this.ExpirationSchedule, instance => instance.ExpirationId, cfg =>
            {
                cfg.Delay = TimeSpan.FromMinutes(Defaults.EposRequestTimeout);

                cfg.Received = e => e.CorrelateById(c => c.Message.CorrelationId);
            });

            this.Initially(
                this.When(this.RequestEvent)
                .Then(x =>
                {
                    this.logger.LogDebug($"init: {x.Data.CorrelationId}");

                    x.Instance.RequestId = x.Data.CorrelationId;

                    // store the operation id from the context issued the request.
                    x.Instance.OperationId = x.Data.OperationId;
                    x.Instance.Token = x.Data.Token;
                    x.Instance.Reaction = x.Data.Reaction;

                    Console.WriteLine($"Start availability: {x.Data.CorrelationId} / {x.Data.OperationId}" );
                })
                .IfElse(
                    x => { return false; },
                    x => x.Then(x =>
                    {
                        this.logger.LogDebug($"{nameof(this.RequestEvent)}: {x.Data.CorrelationId}");
                    }).Finalize(),
                    (x) =>
                    {
                        return x.Schedule(this.ExpirationSchedule, context => context.Init<AvailabilityTimeout>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<AvailabilityRequestActivity>())
                            .TransitionTo(this.Initialized);
                    }));

            this.During(
                 this.Initialized,
                 this.When(this.RequestEvent)
                 .IfElse(
                     x => { return false; },
                     x => x.Then(x =>
                     {
                         this.logger.LogDebug(Defaults.WarningLogMissing);
                     }).Finalize(),
                     (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<AvailabilityTimeout>(new { context.CorrelationId }))
                             .Activity(a => a.OfType<AvailabilityRequestActivity>()))
                             .TransitionTo(this.Running),
                 this.When(this.ResponseEvent)
                 .IfElse(
                     x => { return false; },
                     x => x.Then(x =>
                     {
                         this.logger.LogDebug($"{nameof(this.ResponseEvent)}: {x.Data.CorrelationId}");
                     }).Finalize(),
                     (x) =>
                         x.Schedule(this.ExpirationSchedule, context => context.Init<AvailabilityTimeout>(new { context.CorrelationId }))
                             .Activity(a => a.OfType<AvailabilityResponseActivity>())));

            this.During(
                this.Running,
                this.When(this.ResponseEvent)
                .If(
                    x => { return true; },
                    (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<AvailabilityTimeout>(new { context.CorrelationId }))
                        .Activity(a => a.OfType<AvailabilityResponseActivity>())));

            this.DuringAny(
                this.When(this.ResponseEvent)
                    .Activity(a => a.OfType<AvailabilityResponseActivity>())
                    .If(
                        x => { return x.Instance.Response.IsDone; },
                        x => x.Then(async x =>
                        {
                            this.logger.LogDebug($"{nameof(this.ResponseEvent)}: done {x.Data.CorrelationId}");

                            // publish response immediatelly since it wont work in the reaction itself.
                            if (x.Instance.Reaction.Type == EOperationResponse.BusResponse)
                            {
                                var endpoint = await x.GetSendEndpoint(x.Instance.Reaction.Address);

                                await endpoint.Send<AvailabilityResponse>(
                                    x.Instance.Response,
                                    r =>
                                    {
                                        r.RequestId = x.Instance.RequestId;
                                        r.SetAuth(x.Instance.Token);
                                    });

                                // raise the event manually.
                                // await this.RaiseEvent(x.Instance, this.DoneEvent, x.Instance.Response);
                                // raise the event manually.
                                // await x.Publish(x.Instance.Response);
                            }
                        })),
                this.When(this.ExpirationSchedule.Received)
                    .Then(x =>
                    {
                        this.logger.LogDebug($"{nameof(this.ExpirationSchedule)}: {x.Data.CorrelationId}");

                        // todo: (sm 2023-10-16) mark expiration and notify UI if needed.
                    })
                    .Finalize(),
                this.When(this.DoneEvent)
                    .If(
                        x =>
                        {
                            this.logger.LogDebug($"{nameof(this.DoneEvent)}: {x.Data.CorrelationId}");

                            return true;
                        },
                        (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<AvailabilityTimeout>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<AvailabilityFinalizeActivity>()))
                            .Finalize());

            this.SetCompletedWhenFinalized();
        }

        public State Initialized { get; private set; }

        public State Running { get; private set; }

        public State Done { get; private set; }

        public Event<AvailabilityRequest> RequestEvent { get; private set; }

        public Event<AvailabilityBrand> ResponseEvent { get; private set; }

        public Event<AvailabilityResponse> DoneEvent { get; private set; }

        public Schedule<AvailabilityState, AvailabilityTimeout> ExpirationSchedule { get; private set; }

        private AvailabilityResponse AvailabilityFinal { get; set; }
    }

    public class AvailabilityTimeout : StateMachineTimeout { }
}
