namespace Light.Easy.Gateway.Api.Messaging.Activity
{
    using Automatonymous;
    using GreenPipes;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Gateway.Api.Messaging.Sagas;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Linq;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Shared.Utils;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Tools;
    using Light.Easy.Domain.Security;
    using static Light.Easy.Domain.Common.Constants.ErrorCodes.Container;

    public abstract class AvailabilityActivity<TState, T> : Activity<TState, T>
    {
        public AvailabilityActivity(
            ILogger<AvailabilityActivity<TState, T>> logger,
            IBus bus,
            IMongoService mongo)
        {
            this.Logger = logger;

            this.Bus = bus;

            this.Mongo = mongo;
        }

        protected IBus Bus { get; set; }

        protected ILogger<AvailabilityActivity<TState, T>> Logger { get; set; }

        protected IMongoService Mongo { get; set; }

        public abstract void Accept(StateMachineVisitor visitor);

        public abstract Task Execute(BehaviorContext<TState, T> context, Behavior<TState, T> next);

        public abstract Task Faulted<TException>(BehaviorExceptionContext<TState, T, TException> context, Behavior<TState, T> next)
            where TException : Exception;

        public OperationReaction GetSourceReaction(AvailabilityState instance)
        {
            var react = instance.Reaction;

            // availability is an nested operation - so the reaction can be missing.
            if (react == null)
            {
                var oc = EasyOperationService.FromDatabase(this.Mongo, instance.OperationId);

                if (oc != null && oc.Current.Child != null)
                {
                    react = oc.Current.Child.Reaction;
                }
            }

            return react;
        }

        public virtual void Probe(ProbeContext context)
        {
        }

        protected void Hit()
        {
            System.Diagnostics.Trace.WriteLine("Hit: " + this.GetType().Name);
        }

        protected async Task React(BehaviorContext<AvailabilityState, AvailabilityResponse> context)
        {
            // in this case ther is no context => create virtual one just to use the React method.
            var ctx = new OperationContext()
            {
                Reaction = context.Instance.Reaction ?? this.GetSourceReaction(context.Instance),
                Principal = EasyPrincipal.FromToken(context.Instance.Token)
            };

            // In response we have the collected data.
            await ctx.ReactAsync(this.Bus, context.Instance.Response);
        }
    }

    /// <summary>
    /// Will take care of issuing the availability requests.
    /// </summary>
    public class AvailabilityRequestActivity : AvailabilityActivity<AvailabilityState, AvailabilityRequest>
    {
        public AvailabilityRequestActivity(
            ILogger<AvailabilityActivity<AvailabilityState, AvailabilityRequest>> logger,
            IBus bus,
            IMongoService mongo)
            : base(logger, bus, mongo)
        {
        }

        public override void Accept(StateMachineVisitor visitor)
        {

        }

        public override async Task Execute(
            BehaviorContext<AvailabilityState, AvailabilityRequest> context,
            Behavior<AvailabilityState, AvailabilityRequest> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<AvailabilityState, AvailabilityRequest> payload))
            {
                this.Logger.LogInformation(Light.Easy.Domain.Common.Messages.Log.GetActivity(context.Data.OperationId.ToString()));
            }

            // very importatn so MT can match virtual queue with the statemachine e.g. to deliver the result directly to await client in controller.
            if (this.GetSourceReaction(context.Instance).Type == EOperationResponse.BusResponse)
            {
                context.Instance.RequestId = payload.RequestId;
            }

            // store the addess of the bus.client. If reaction is null - then response will be delivered to HUB e.g. Rection is in Parent.
            if (context.Instance.Reaction != null)
            {
                context.Instance.Reaction.Address = payload.ResponseAddress;
            }

            await this.Run(payload, context.Instance, context.Data);

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<AvailabilityState, AvailabilityRequest, TException> context, Behavior<AvailabilityState, AvailabilityRequest> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context) => base.Probe(context);

        private async Task Run(
            SagaConsumeContext<AvailabilityState, AvailabilityRequest> payload,
            AvailabilityState state,
            AvailabilityRequest request)
        {
            state.Response = this.Prepare(request);

            foreach (var b in request.Brands)
            {
                var ep = ContainerContext.Current.Configuration.Messaging.Get(b, Constants.MessageEndpoints.Availability);

                if (ep == null)
                {
                    throw new EasyException(ErrorCodes.Internal.EndpointNotRegistered, "endpoint " + b);
                }

                this.Logger.LogDebug(Messages.Log.GetActivity("request " + b));

                ISendEndpoint send = await this.Bus.GetSendEndpoint(new Uri(ep.Url.ToLower()));

                this.Logger.LogDebug("Send it to " + ep.Url);

                await send.Send(
                    AvailabilityRequestHook.FromParent(request, payload.CorrelationId),
                    typeof(AvailabilityRequestHook),
                    context => { context.SetAuth(state.Token); });
            }
        }

        private AvailabilityResponse Prepare(AvailabilityRequest request)
        {
            return new AvailabilityResponse()
            {
                Address = request.Address,
                CorrelationId = request.CorrelationId,
                Collection = request.Brands
                    .Select(x => new AvailabilityBrand(x))
                    .ToDictionary(k => k.Id, v => v)
            };
        }
    }

    public class AvailabilityResponseActivity : AvailabilityActivity<AvailabilityState, AvailabilityBrand>
    {
        public AvailabilityResponseActivity(
            ILogger<AvailabilityActivity<AvailabilityState, AvailabilityBrand>> logger,
            IBus bus,
            IMongoService mongo)
            : base(logger, bus, mongo)
        {
        }

        public override void Accept(StateMachineVisitor visitor)
        {
        }

        public override async Task Execute(BehaviorContext<AvailabilityState, AvailabilityBrand> context, Behavior<AvailabilityState, AvailabilityBrand> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<AvailabilityState, AvailabilityBrand> payload))
            {
                this.Logger.LogInformation(Messages.Log.GetActivity(context.Data.Id.ToString()));
            }

            // log the brand id which was delivered.
            this.Logger.LogDebug(Messages.Log.GetActivity(" arrived for " + context.Data.Id));

            // collect responses with status.
            context.Instance.Response.Collect(context.Data.AutoStatus());

            // notify saga if final.
            if (context.Instance.Response.IsDone)
            {
                context.Instance.Reaction = this.GetSourceReaction(context.Instance);

                if (context.Instance.Reaction.Type == EOperationResponse.Hub)
                {
                    await this.Bus.Publish<AvailabilityResponse>(context.Instance.Response);
                }
            }

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<AvailabilityState, AvailabilityBrand, TException> context, Behavior<AvailabilityState, AvailabilityBrand> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context) => base.Probe(context);
    }

    public class AvailabilityFinalizeActivity : AvailabilityActivity<AvailabilityState, AvailabilityResponse>
    {
        public AvailabilityFinalizeActivity(
            ILogger<AvailabilityActivity<AvailabilityState, AvailabilityResponse>> logger,
            IBus bus,
            IMongoService mongo)
            : base(logger, bus, mongo)
        {
        }

        public override void Accept(StateMachineVisitor visitor)
        {
        }

        public override async Task Execute(BehaviorContext<AvailabilityState, AvailabilityResponse> context, Behavior<AvailabilityState, AvailabilityResponse> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<AvailabilityState, AvailabilityBrand> payload))
            {
                this.Logger.LogInformation(Light.Easy.Domain.Common.Messages.Log.GetActivity(context.Data.CorrelationId.ToString()));
            }

            // set proper status for requests which are neither done not failed.
            foreach (var b in context.Data.Collection)
            {
                if (b.Value.Status == Easy.Domain.Common.Enums.ERequestStatus.Running)
                {
                    b.Value.Status = Easy.Domain.Common.Enums.ERequestStatus.Timeout;
                }
            }

            var react = this.GetSourceReaction(context.Instance);

            // BusResponse are being ansewered directly in the statemachine.
            if (react.Type != EOperationResponse.BusResponse)
            {
                await this.React(context);
            }

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<AvailabilityState, AvailabilityResponse, TException> context, Behavior<AvailabilityState, AvailabilityResponse> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context) => base.Probe(context);
    }
}
