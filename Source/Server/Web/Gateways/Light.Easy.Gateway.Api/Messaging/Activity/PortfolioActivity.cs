namespace Light.Easy.Gateway.Api.Messaging.Activity
{
    using Automatonymous;
    using GreenPipes;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;
    using static Light.Easy.Gateway.Api.Messaging.Sagas.PortfolioStateMachine;
    using Light.Easy.Domain.Messaging.Tools;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Gateway.Api.Messaging.Sagas;
    using Light.Easy.Domain.Common.Utils;
    using System.Net.Http;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Domain.Abstractions;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Security;

    public abstract class PortfolioActivity<TState, T> : Activity<TState, T>
    {
        public PortfolioActivity(
            ILogger<PortfolioActivity<TState, T>> logger,
            IBus bus,
            IMongoService mongo,
            ICache cache)
        {
            this.Logger = logger;

            this.Bus = bus;

            this.Mongo = mongo;

            this.Cache = cache;
        }

        protected IBus Bus { get; set; }

        protected ILogger<PortfolioActivity<TState, T>> Logger { get; set; }

        protected IMongoService Mongo { get; set; }

        protected ICache Cache { get; set; }

        public abstract void Accept(StateMachineVisitor visitor);

        public abstract Task Execute(BehaviorContext<TState, T> context, Behavior<TState, T> next);

        public abstract Task Faulted<TException>(BehaviorExceptionContext<TState, T, TException> context, Behavior<TState, T> next)
            where TException : Exception;

        public virtual void Probe(ProbeContext context)
        {
        }

        protected void Hit()
        {
            System.Diagnostics.Trace.WriteLine("Hit: " + this.GetType().Name);
        }

        protected async Task React(BehaviorContext<PortfolioState, PortfolioResponse> context)
        {
            // in this case ther is no context => create virtual one just to use the React method.
            var ctx = new OperationContext()
            {
                Reaction = context.Instance.Reaction,
                Principal = EasyPrincipal.FromToken(context.Instance.Token)
            };

            // In response we have the collected data.
            await ctx.ReactAsync(this.Bus, context.Instance.Response);
        }
    }

    /// <summary>
    /// Will take care of issuing the portfolio requests.
    /// </summary>
    public class PortfolioRequestActivity : PortfolioActivity<PortfolioState, PortfolioRequest>
    {
        public PortfolioRequestActivity(
            ILogger<PortfolioActivity<PortfolioState, PortfolioRequest>> logger,
            IBus bus,
            IMongoService mongo,
            ICache cache)
            : base(logger, bus, mongo, cache)
        {
        }

        public override void Accept(StateMachineVisitor visitor)
        {

        }

        public override async Task Execute(
            BehaviorContext<PortfolioState, PortfolioRequest> context,
            Behavior<PortfolioState, PortfolioRequest> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<PortfolioState, PortfolioRequest> payload))
            {
                this.Logger.LogInformation(Light.Easy.Domain.Common.Messages.Log.GetActivity(context.Data.CorrelationId.ToString()));
            }

            context.Instance.RequestId = payload.RequestId;

            // store the addess of the bus.client.
            context.Instance.Reaction.Address = payload.ResponseAddress;

            await this.Run(payload, context.Instance, context.Data);

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<PortfolioState, PortfolioRequest, TException> context, Behavior<PortfolioState, PortfolioRequest> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context) => base.Probe(context);

        private async Task Run(
            SagaConsumeContext<PortfolioState, PortfolioRequest> payload,
            PortfolioState state,
            PortfolioRequest request)
        {
            state.Response = this.Prepare(request);

            var epm = await this.GetEpm();

            foreach (var b in request.Brands)
            {
                this.Logger.LogDebug("Run portfolio for " + b);

                var ep = ContainerContext.Current.Configuration.Messaging.Get(b, Constants.MessageEndpoints.Portfolio);

                if (ep == null)
                {
                    throw new EasyException(ErrorCodes.Internal.EndpointNotRegistered, "endpoint " + b);
                }

                ISendEndpoint send = await this.Bus.GetSendEndpoint(new Uri(ep.Url.ToLower()));

                this.Logger.LogDebug("Send it to " + ep.Url);

                await send.Send(
                    PortfolioRequestHook.FromParent(request, epm.Where(x => x.Id == b).FirstOrDefault()),
                    typeof(PortfolioRequestHook),
                    context => { context.SetAuth(state.Token); });
            }
        }

        private async Task<IEnumerable<BrandEPM>> GetEpm()
        {
            // todo: (2024-01-24) sm: Epm models should go to Essentials.
            var res = await this.Cache.GetObjectAsync<EpmCache>("epm::global");

            if (res == null)
            {
                throw new EasyException(ErrorCodes.Container.Gateway.EpmCacheMissing);
            }

            return res.Brands;
        }

        private PortfolioResponse Prepare(PortfolioRequest request)
        {
            return new PortfolioResponse()
            {
                CorrelationId = request.CorrelationId,

                Collection = request.Brands
                    .Select(x => new PortfolioBrand(x) { Status = Easy.Domain.Common.Enums.ERequestStatus.Running })
                    .ToDictionary(k => k.Id, v => v)
            };
        }
    }

    public class PortfolioResponseActivity : PortfolioActivity<PortfolioState, PortfolioBrand>
    {
        public PortfolioResponseActivity(
            ILogger<PortfolioActivity<PortfolioState, PortfolioBrand>> logger,
            IBus bus,
            IMongoService mongo,
            ICache cache)
            : base(logger, bus, mongo, cache)
        {
        }

        public override void Accept(StateMachineVisitor visitor)
        {
        }

        public override async Task Execute(BehaviorContext<PortfolioState, PortfolioBrand> context, Behavior<PortfolioState, PortfolioBrand> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<PortfolioState, PortfolioBrand> payload))
            {
                this.Logger.LogInformation(Messages.Log.GetActivity(context.Data.Id.ToString()));
            }

            // log the brand id which was delivered.
            this.Logger.LogDebug(Messages.Log.GetActivity($"arrived for {context.Data.Id} {context.Data.CorrelationId}"));

            // collect responses with status.
            context.Instance.Response.Collect(context.Data.AutoStatus());

            // notify saga if final.
            if (context.Instance.Reaction.Type == EOperationResponse.Hub && context.Instance.Response.IsDone)
            {
                await this.Bus.Publish<PortfolioResponse>(context.Instance.Response);
            }

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<PortfolioState, PortfolioBrand, TException> context, Behavior<PortfolioState, PortfolioBrand> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context) => base.Probe(context);
    }

    public class PortfolioFinalizeActivity : PortfolioActivity<PortfolioState, PortfolioResponse>
    {
        public PortfolioFinalizeActivity(
            ILogger<PortfolioActivity<PortfolioState, PortfolioResponse>> logger,
            IBus bus,
            IMongoService mongo,
            ICache cache)
            : base(logger, bus, mongo, cache)
        {
        }

        public override void Accept(StateMachineVisitor visitor)
        {
        }

        public override async Task Execute(BehaviorContext<PortfolioState, PortfolioResponse> context, Behavior<PortfolioState, PortfolioResponse> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<PortfolioState, PortfolioResponse> payload))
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

            // BusResponse are being ansewered directly in the statemachine.
            if (context.Instance.Reaction.Type != EOperationResponse.BusResponse)
            {
                await this.React(context);
            }

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<PortfolioState, PortfolioResponse, TException> context, Behavior<PortfolioState, PortfolioResponse> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context) => base.Probe(context);
    }
}
