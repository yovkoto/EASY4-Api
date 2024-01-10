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

    public abstract class AvailabilityActivity<TState, T> : Activity<TState, T>
    {
        public AvailabilityActivity(
            IEposClientService epos,
            ILogger<AvailabilityActivity<TState, T>> logger,
            IBus bus,
            IMongoService mongo)
        {
            this.Epos = epos;

            this.Logger = logger;

            this.Bus = bus;

            this.Mongo = mongo;
        }

        protected IBus Bus { get; set; }

        protected IEposClientService Epos { get; set; }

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
    }

    /// <summary>
    /// Will take care of issuing the availability requests.
    /// </summary>
    public class AvailabilityRequestActivity : AvailabilityActivity<AvailabilityState, CheckAvailabilityRequest>
    {
        public AvailabilityRequestActivity(
            IEposClientService epos,
            ILogger<AvailabilityActivity<AvailabilityState, CheckAvailabilityRequest>> logger,
            IBus bus,
            IMongoService mongo)
            : base(logger, bus, null)
        {
        }

        public override void Accept(StateMachineVisitor visitor)
        {

        }

        public override async Task Execute(
            BehaviorContext<AvailabilityState, CheckAvailabilityRequest> context,
            Behavior<AvailabilityState, CheckAvailabilityRequest> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<AvailabilityState, EposCacheItem> payload))
            {
                this.Logger.LogInformation(Light.Easy.Domain.Common.Messages.Log.GetActivity(context.Data.TaskId));
            }

            await this.Epos.MakeRequest(context.Data.Request.GetStream(), context.Data.TaskId);

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<AvailabilityState, EposRequestItem, TException> context, Behavior<AvailabilityState, EposRequestItem> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }

        private void Run(AvailabilityState state)
        {
            var request = state.Context.Model as CheckAvailabilityRequest;

            state.Response = this.Prepare(state);

            this.AvailabilityFinal = new CheckAvailabilityResponse();
            this.AvailabilityFinal.Brands = new System.Collections.Generic.List<AvailabilityBrand>();

            var messageKabel = new KabelAvailabilityRequestSAGA() { AddressId = context.Data.Address.AddressId, CorrelationId = context.Instance.CorrelationId };
            await context.Publish(messageKabel);
            var kabel = new AvailabilityBrand() { Status = ERequestStatus.Running, Key = BrandKeys.Cable };
            this.AvailabilityFinal.Brands.Add(kabel);

            var messageTivano = new TivanoAvailabilityRequestSAGA()
            {
                Address = context.Data.Address,
                CorrelationId = context.Instance.CorrelationId
            };
            await context.Publish(messageTivano);
            var tivano = new AvailabilityBrand() { Status = ERequestStatus.Running, Key = BrandKeys.Tivano };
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
        }

        private CheckAvailabilityResponse Prepare(AvailabilityState state)
        {
            var request = state.Context.Model as CheckAvailabilityRequest;

            return new Easy.Domain.Shared.Models.CheckAvailability.CheckAvailabilityResponse()
            {
                Brands = request.Brands
                    .Select(x => new Easy.Domain.Shared.Models.CheckAvailability.AvailabilityBrand(x))
                    .ToList()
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

        public override async Task Execute(BehaviorContext<AvailabilityState, AvailabilityBrand> context, Behavior<AvailabilityState, EposResponseItem> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<AvailabilityState, AvailabilityBrand> payload))
            {
                this.Logger.LogInformation(Light.Easy.Domain.Common.Messages.Log.GetActivity(context.Data.TaskId));
            }

            // collect responses
            var item = await this.EposCache.Auto<EposCacheItem>(context.Data.TaskId, (x) =>
            {
                x.Collect(context.Data);
            });

            await this.EposCache.Save(item);

            // notify saga
            if (item.IsDone)
            {
                await this.Bus.Publish<EposDoneItem>(item);
            }

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<AvailabilityState, EposResponseItem, TException> context, Behavior<AvailabilityState, EposResponseItem> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }
    }

    public class AvailabilityFinalizeActivity
    {
    
    }
}
