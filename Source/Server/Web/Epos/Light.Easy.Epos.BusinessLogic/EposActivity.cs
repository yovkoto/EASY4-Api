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

    public class EposProcessItemActivity : Activity<EposState, EposRequestItem>
    {
        public void Accept(StateMachineVisitor visitor)
        {
            throw new NotImplementedException();
        }

        public Task Execute(BehaviorContext<EposState, EposRequestItem> context, Behavior<EposState, EposRequestItem> next)
        {
            throw new NotImplementedException();
        }

        public Task Faulted<TException>(BehaviorExceptionContext<EposState, EposRequestItem, TException> context, Behavior<EposState, EposRequestItem> next) where TException : Exception
        {
            throw new NotImplementedException();
        }

        public void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }
    }

    public class EposResponseActivity : Activity<EposState, EposResponseItem>
    {
        private readonly IEposClientService epos;
        private readonly ILogger<EposResponseActivity> logger;
        private readonly IEposCacheService eposCache;

        public EposResponseActivity(
            IEposClientService epos,
            ILogger<EposResponseActivity> logger,
            IEposCacheService eposCache)
        {
            this.epos = epos;

            this.logger = logger;

            this.eposCache = eposCache;
        }

        public void Accept(StateMachineVisitor visitor)
        {

        }

        public async Task Execute(BehaviorContext<EposState, EposResponseItem> context, Behavior<EposState, EposResponseItem> next)
        {
            if (context.TryGetPayload(out SagaConsumeContext<EposState, EposResponseItem> payload))
            {
                this.logger.LogInformation("Activity being hit: " + context.Data.TaskId);
            }

            var item = await this.eposCache.Load<EposCacheItem>(context.Data.TaskId);

            item.Collect(context.Data);

            await next.Execute(context);
        }

        public Task Faulted<TException>(BehaviorExceptionContext<EposState, EposResponseItem, TException> context, Behavior<EposState, EposResponseItem> next)
            where TException : Exception
        {
            return next.Faulted(context);
        }

        public void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }
    }
}
