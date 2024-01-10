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

    public class AvailabilityState : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public int CurrentState { get; set; }

        public Guid? RequestId { get; set; }

        public Guid? ExpirationId { get; set; }

        public OperationContext Context { get; set; }

        public CheckAvailabilityResponse Response { get; set; }
    }

    public class AvailabilityStateMachine : MassTransitStateMachine<AvailabilityState>
    {
        private readonly IHubContext<PortalHub> portalHub;

        private readonly ILogger<AvailabilityStateMachine> logger;

        public AvailabilityStateMachine(
            ILogger<AvailabilityStateMachine> logger,
            IHubContext<PortalHub> portalHub)
        {
            this.portalHub = portalHub;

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
                    x.Instance.TaskId = x.Data.TaskId;
                })
                .IfElse(
                    x => { return false; }, // dummy check
                    x => x.Then(x =>
                    {
                        this.logger.LogWarning("usefull information");
                    }).Finalize(),
                    (x) =>
                    {
                        return x.Schedule(this.ExpirationSchedule, context => context.Init<EposTimeout>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<AvailabilityRequestActivity>())
                            .TransitionTo(this.Initialized);
                    }));

            this.During(
                 this.Initialized,
                 this.When(this.RequestEvent)
                 .IfElse(
                     x => { return false; }, // dummy check
                     x => x.Then(x =>
                     {
                         this.logger.LogWarning("usefull information");
                     }).Finalize(),
                     (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<AvailabilityTimeout>(new { context.CorrelationId }))
                             .Activity(a => a.OfType<AvailabilityRequestActivity>()))
                             .TransitionTo(this.Running),
                 this.When(this.ResponseEvent)
                 .IfElse(
                     x => { return false; }, // dummy check
                     x => x.Then(x =>
                     {
                         this.logger.LogWarning("usefull information");
                     }).Finalize(),
                     (x) =>
                         x.Schedule(this.ExpirationSchedule, context => context.Init<EposTimeout>(new { context.CorrelationId }))
                             .Activity(a => a.OfType<EposResponseActivity>())));

            this.During(
                this.Running,
                this.When(this.ResponseEvent)
                .If(
                    x => { return true; },
                    (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<EposTimeout>(new { context.CorrelationId }))
                        .Activity(a => a.OfType<EposResponseActivity>())));

            this.During(
                this.Running,
                this.When(
                     this.ResponseReceivedEvent)
                     .Then(context =>
                     {
                         var index = this.AvailabilityFinal.Brands.FindIndex(x => x.Key == context.Data.Microservice);

                         if (index > -1)
                         {
                             this.AvailabilityFinal.Brands[index] = JsonConvert.DeserializeObject<AvailabilityBrand>(context.Data.ResponseData.ToString());
                             //keep very important will notify the ui
                             //this.portalHub.Clients.All.SendAsync("SendAvailabilityResponse", this.AvailabilityFinal);
                         }
                     })
                     .If(
                        x =>
                      this.AvailabilityFinal.Brands.Count(b => b.Status != ERequestStatus.Running) == 2, v => v.TransitionTo(this.SagaCompleted)));
            //this.AvailabilityFinal.Brands.Any(b => b.Status == EAvailabilityRequestStatus.Done), v => v.TransitionTo(this.SagaCompleted)));

            this.DuringAny(
                this.When(this.ExpirationSchedule.Received)
                    .Then(x =>
                    {
                        this.logger.LogWarning("epos saga expired " + x.Data.CorrelationId);

                        // todo: (sm 2023-10-16) mark expiration and notify UI if needed.
                    })
                    .Finalize(),
                this.When(this.DoneEvent)
                    .If(
                        x => { return true; },
                        (x) => x.Schedule(this.ExpirationSchedule, context => context.Init<AvailabilityTimeout>(new { context.CorrelationId }))
                            .Activity(a => a.OfType<AvailabilityFinalizeActivity>()))
                            .Finalize());

            this.SetCompletedWhenFinalized();
        }

        public State Initialized { get; private set; }

        public State Running { get; private set; }

        public State Done { get; private set; }

        public Event<CheckAvailabilityRequest> RequestEvent { get; private set; }

        public Event<AvailabilityGetSingleResponse> ResponseEvent { get; private set; }

        public Event<AllResponsesReceived> DoneEvent { get; private set; }

        public Schedule<AvailabilityState, AvailabilityTimeout> ExpirationSchedule { get; private set; }

        private CheckAvailabilityResponse AvailabilityFinal { get; set; }
    }

    public class AvailabilityTimeout
    {
        public Guid CorrelationId { get; set; }
    }
}
