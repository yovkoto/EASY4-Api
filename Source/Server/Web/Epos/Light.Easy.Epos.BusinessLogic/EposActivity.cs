namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Automatonymous;
    using GreenPipes;
    using Light.Easy.Domain.Security;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Model;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public abstract class EposActivity<TState, T> : Activity<TState, T>
    {
        public EposActivity(
            IEposClientService epos,
            ILogger<EposResponseActivity> logger,
            IEposCacheService eposCache)
        {
            this.Epos = epos;

            this.Logger = logger;

            this.EposCache = eposCache;
        }

        public abstract void Accept(StateMachineVisitor visitor);

        public abstract Task Execute(BehaviorContext<TState, T> context, Behavior<TState, T> next);

        public abstract Task Faulted<TException>(BehaviorExceptionContext<TState, T, TException> context, Behavior<TState, T> next)
            where TException : Exception;

        public abstract void Probe(ProbeContext context);

        protected IEposClientService Epos { get; set; }

        protected ILogger<EposResponseActivity> Logger { get; set; }

        protected IEposCacheService EposCache { get; set; }
    }

    /// <summary>
    /// Will take care of issuing the epos xml request.
    /// </summary>
    public class EposRequestActivity : Activity<EposState, EposRequestItem>
    {
        private readonly IEposClientService epos;
        private readonly ILogger<EposRequestActivity> logger;

        public EposRequestActivity(
            IEposClientService epos,
            ILogger<EposRequestActivity> logger)
        {
            this.epos = epos;

            this.logger = logger;
        }

        public void Accept(StateMachineVisitor visitor)
        {

        }

        public async Task Execute(BehaviorContext<EposState, EposRequestItem> context, Behavior<EposState, EposRequestItem> next)
        {
            if (context.TryGetPayload(out SagaConsumeContext<EposState, EposCacheItem> payload))
            {
                this.logger.LogInformation("Activity being hit: " + context.Data.TaskId);
            }

            await this.epos.MakeRequest(context.Data.Request.GetStream());

            await next.Execute(context);
        }

        public Task Faulted<TException>(BehaviorExceptionContext<EposState, EposRequestItem, TException> context, Behavior<EposState, EposRequestItem> next)
            where TException : Exception
        {
            return next.Faulted(context);
        }

        public void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }
    }

    public class EposProcessItemActivity : EposActivity<EposState, EposRequestItem>
    {
        public override void Accept(StateMachineVisitor visitor)
        {
            throw new NotImplementedException();
        }

        public override Task Execute(BehaviorContext<EposState, EposRequestItem> context, Behavior<EposState, EposRequestItem> next)
        {
            throw new NotImplementedException();
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<EposState, EposRequestItem, TException> context, Behavior<EposState, EposRequestItem> next) where TException : Exception
        {
            throw new NotImplementedException();
        }

        public override void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }
    }

    public class EposResponseActivity : EposActivity<EposState, EposResponseItem>
    {
        public EposResponseActivity(
            IEposClientService epos,
            ILogger<EposResponseActivity> logger,
            IEposCacheService eposCache)
            : base(epos, logger, eposCache)
        {
        }

        public override void Accept(StateMachineVisitor visitor)
        {
        }

        public override async Task Execute(BehaviorContext<EposState, EposResponseItem> context, Behavior<EposState, EposResponseItem> next)
        {
            if (context.TryGetPayload(out SagaConsumeContext<EposState, EposResponseItem> payload))
            {
                this.Logger.LogInformation("Activity being hit: " + context.Data.TaskId);
            }

            // collect responses
            await this.EposCache.Auto<EposCacheItem>(context.Data.TaskId, (x) =>
            {
                x.Collect(context.Data);
            });

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<EposState, EposResponseItem, TException> context, Behavior<EposState, EposResponseItem> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// This activity will take care of thi final operations and transportation of the response.
    /// </summary>
    public class EposFinalizeActivity : EposActivity<EposState, EposDoneItem>
    {
        public EposFinalizeActivity(
            IEposClientService epos,
            ILogger<EposResponseActivity> logger,
            IEposCacheService eposCache)
            : base(epos, logger, eposCache)
        {
        }

        public override void Accept(StateMachineVisitor visitor)
        {
        }

        public override async Task Execute(BehaviorContext<EposState, EposDoneItem> context, Behavior<EposState, EposDoneItem> next)
        {
            if (context.TryGetPayload(out SagaConsumeContext<EposState, EposDoneItem> payload))
            {
                this.Logger.LogInformation("Activity being hit: " + context.Data.TaskId);
            }

            // collect responses
            await this.EposCache.Auto<EposCacheItem>(context.Data.TaskId, (x) =>
            {
                x.Collect(context.Data);
            });

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<EposState, EposDoneItem, TException> context, Behavior<EposState, EposDoneItem> next)
        {
            return next.Faulted(context);
        }

        public override void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }
    }
}
