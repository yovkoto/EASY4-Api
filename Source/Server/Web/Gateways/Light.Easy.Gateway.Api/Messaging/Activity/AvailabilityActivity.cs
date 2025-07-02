namespace Light.Easy.Gateway.Api.Messaging.Activity
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Messaging.Tools;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Gateway.Api.Messaging.Sagas;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public abstract class AvailabilityActivity<TState, T> : IStateMachineActivity<TState, T>
        where TState : class, SagaStateMachineInstance
        where T : class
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

        public abstract Task Execute(BehaviorContext<TState, T> context, IBehavior<TState, T> next);

        public abstract Task Faulted<TException>(BehaviorExceptionContext<TState, T, TException> context, IBehavior<TState, T> next)
            where TException : Exception;

        public virtual void Probe(ProbeContext context)
        {
        }

        protected void Hit()
        {
            System.Diagnostics.Trace.WriteLine("Hit: " + this.GetType().Name);
        }

        protected async Task React(AvailabilityState state, AvailabilityResponse data)
        {
            var ctx = EasyOperationService.FromDatabase(this.Mongo, state.OperationId);

            // the target of the operation is within the Child operation.
            await ctx.Current.Child.ReactAsync(this.Bus, data);
        }
    }

    /// <summary>
    /// Will take care of issuing the availability requests.
    /// </summary>
    public class AvailabilityRequestActivity : AvailabilityActivity<AvailabilityState, AvailabilityRequest>
    {
        public AvailabilityRequestActivity(ILogger<AvailabilityActivity<AvailabilityState, AvailabilityRequest>> logger, IBus bus)
            : base(logger, bus, null)
        {
        }

        public override void Accept(StateMachineVisitor visitor)
        {
        }

        public override async Task Execute(
            BehaviorContext<AvailabilityState, AvailabilityRequest> context,
            IBehavior<AvailabilityState, AvailabilityRequest> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<AvailabilityState, AvailabilityRequest> payload))
            {
                this.Logger.LogInformation(Messages.Log.GetActivity(context.Message.OperationId.ToString()));
            }

            await this.Run(payload, context.Saga, context.Message);

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<AvailabilityState, AvailabilityRequest, TException> context, IBehavior<AvailabilityState, AvailabilityRequest> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context) => base.Probe(context);

        private async Task Run(SagaConsumeContext<AvailabilityState, AvailabilityRequest> payload, AvailabilityState state, AvailabilityRequest request)
        {
            state.Response = this.Prepare(request);

            foreach (var b in request.Brands)
            {
                var ep = ContainerContext.Current.Configuration.Messaging.Get(b, MessageEndpoints.Availability);

                if (ep == null)
                {
                    throw new EasyException(ErrorCodes.Internal.EndpointNotRegistered, "endpoint " + b);
                }

                ISendEndpoint send = await this.Bus.GetSendEndpoint(new Uri(ep.Url.ToLower()));

                await send.Send(AvailabilityRequestHook.FromParent(request, payload.CorrelationId), typeof(AvailabilityRequestHook), context => { context.SetPrincipal(payload.GetPrincipal()); });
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

        public override async Task Execute(BehaviorContext<AvailabilityState, AvailabilityBrand> context, IBehavior<AvailabilityState, AvailabilityBrand> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<AvailabilityState, AvailabilityBrand> payload))
            {
                this.Logger.LogInformation(Messages.Log.GetActivity(context.Message.Id.ToString()));
            }

            // log the brand id which was delivered.
            this.Logger.LogDebug(Messages.Log.GetActivity(" arrived for " + context.Message.Id));

            // collect responses with status.
            context.Saga.Response.Collect(context.Message.AutoStatus());

            await next.Execute(context);

            // notify saga if final.
            if (context.Saga.Response.IsDone)
            {
                await this.Bus.Publish<AvailabilityResponse>(context.Saga.Response);
            }
            else
            {
                // notify the issuer.
                await this.React(context.Saga, context.Saga.Response);
            }
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<AvailabilityState, AvailabilityBrand, TException> context, IBehavior<AvailabilityState, AvailabilityBrand> next)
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

        public override async Task Execute(BehaviorContext<AvailabilityState, AvailabilityResponse> context, IBehavior<AvailabilityState, AvailabilityResponse> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<AvailabilityState, AvailabilityBrand> payload))
            {
                this.Logger.LogInformation(Messages.Log.GetActivity(context.Message.CorrelationId.ToString()));
            }

            // set proper status for requests which are neither done not failed.
            foreach (var b in context.Message.Collection)
            {
                if (b.Value.Status == Easy.Domain.Common.Enums.ERequestStatus.Running)
                {
                    b.Value.Status = Easy.Domain.Common.Enums.ERequestStatus.Timeout;
                }
            }

            // notify the issuer.
            await this.React(context.Saga, context.Message);

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<AvailabilityState, AvailabilityResponse, TException> context, IBehavior<AvailabilityState, AvailabilityResponse> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context) => base.Probe(context);
    }
}
