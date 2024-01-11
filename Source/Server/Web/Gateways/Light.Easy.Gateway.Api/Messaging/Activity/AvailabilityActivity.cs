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
    using Light.Easy.Domain.Messaging.Tools;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Domain.Common;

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

        public abstract void Probe(ProbeContext context);

        protected void Hit()
        {
            System.Diagnostics.Trace.WriteLine("Hit: " + this.GetType().Name);
        }

        protected async Task React(AvailabilityState state, AvailabilityResponse data)
        {
            var ctx = EasyOperationService.FromDatabase(this.Mongo, state.OperationId);

            await ctx.Current.ReactAsync(this.Bus, data);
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
            : base(logger, bus, null)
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

            await this.Run(context.Instance, context.Data);
            //await this.Epos.MakeRequest(context.Data.Request.GetStream(), context.Data.TaskId);

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<AvailabilityState, AvailabilityRequest, TException> context, Behavior<AvailabilityState, AvailabilityRequest> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }

        private async Task Run(AvailabilityState state, AvailabilityRequest request)
        {
            state.Response = this.Prepare(request);

            var ep = MessagePool.Get(BrandKeys.Cable, Constants.MessagePools.Availability);

            ISendEndpoint send = await this.Bus.GetSendEndpoint(new Uri(ep.Url.ToLower()));

            await send.Send(request, typeof(AvailabilityRequest));

            //this.AvailabilityFinal = new AvailabilityResponse();
            //this.AvailabilityFinal.Brands = new System.Collections.Generic.List<AvailabilityBrand>();

            //var messageKabel = new KabelAvailabilityRequestSAGA() { AddressId = context.Data.Address.AddressId, CorrelationId = context.Instance.CorrelationId };
            //await context.Publish(messageKabel);
            //var kabel = new AvailabilityBrand() { Status = ERequestStatus.Running, Key = BrandKeys.Cable };
            //this.AvailabilityFinal.Brands.Add(kabel);

            //var messageTivano = new TivanoAvailabilityRequestSAGA()
            //{
            //    Address = context.Data.Address,
            //    CorrelationId = context.Instance.CorrelationId
            //};
            //await context.Publish(messageTivano);
            //var tivano = new AvailabilityBrand() { Status = ERequestStatus.Running, Key = BrandKeys.Tivano };
            //this.AvailabilityFinal.Brands.Add(tivano);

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
        }

        private AvailabilityResponse Prepare(AvailabilityRequest request)
        {
            return new AvailabilityResponse()
            {
                Address = request.Address,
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
            IBus bus)
            : base(logger, bus, null)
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
                this.Logger.LogInformation(Light.Easy.Domain.Common.Messages.Log.GetActivity(context.Data.Id.ToString()));
            }

            // log the brand id which was delivered.
            this.Logger.LogDebug(Light.Easy.Domain.Common.Messages.Log.GetActivity(" arrived for " + context.Data.Id));

            // collect responses with status.
            context.Instance.Response.Collect(context.Data.AutoStatus());

            // notify saga if final.
            if (context.Instance.Response.IsDone)
            {
                await this.Bus.Publish<AvailabilityResponse>(context.Instance.Response);
            }
            else
            {
                // notify the issuer.
                await this.React(context.Instance, context.Instance.Response);
            }

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<AvailabilityState, AvailabilityBrand, TException> context, Behavior<AvailabilityState, AvailabilityBrand> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }
    }

    public class AvailabilityFinalizeActivity : AvailabilityActivity<AvailabilityState, AvailabilityResponse>
    {
        public AvailabilityFinalizeActivity(
            ILogger<AvailabilityActivity<AvailabilityState, AvailabilityResponse>> logger,
            IBus bus)
            : base(logger, bus, null)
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

            // notify the issuer.
            await this.React(context.Instance, context.Instance.Response);

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<AvailabilityState, AvailabilityResponse, TException> context, Behavior<AvailabilityState, AvailabilityResponse> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }
    }

}
