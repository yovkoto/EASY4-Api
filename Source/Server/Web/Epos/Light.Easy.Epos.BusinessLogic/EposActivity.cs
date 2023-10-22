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

    public class EposActivity : Activity<EposState, EposCacheItem>
    {
        private readonly IEposClientService epos;
        private readonly ILogger<EposActivity> logger;

        public EposActivity(
            IEposClientService epos,
            ILogger<EposActivity> logger)
        {
            this.epos = epos;

            this.logger = logger;
        }

        public void Accept(StateMachineVisitor visitor)
        {

        }

        public async Task Execute(BehaviorContext<EposState, EposCacheItem> context, Behavior<EposState, EposCacheItem> next)
        {
            if (context.TryGetPayload(out SagaConsumeContext<EposState, EposCacheItem> payload))
            {
                this.logger.LogInformation("Activity being hit: " + context.Data.TaskId);
            }

            await this.epos.MakeRequest(context.Data.Request.Model.XmlToStream());

            await next.Execute(context);
        }

        public Task Faulted<TException>(BehaviorExceptionContext<EposState, EposCacheItem, TException> context, Behavior<EposState, EposCacheItem> next)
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
