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

    public class EposRequestActivity : Activity<EposState, EposRequest>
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

        public async Task Execute(BehaviorContext<EposState, EposRequest> context, Behavior<EposState, EposRequest> next)
        {
            if (context.TryGetPayload(out SagaConsumeContext<EposState, EposCacheItem> payload))
            {
                this.logger.LogInformation("Activity being hit: " + context.Data.TaskId);
            }

            await this.epos.MakeRequest(context.Data.Request.GetStream());

            await next.Execute(context);
        }

        public Task Faulted<TException>(BehaviorExceptionContext<EposState, EposRequest, TException> context, Behavior<EposState, EposRequest> next)
            where TException : Exception
        {
            return next.Faulted(context);
        }

        public void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }
    }

    public class EposProcessItemActivity : Activity<EposState, EposRequest>
    {
        public void Accept(StateMachineVisitor visitor)
        {
            throw new NotImplementedException();
        }

        public Task Execute(BehaviorContext<EposState, EposRequest> context, Behavior<EposState, EposRequest> next)
        {
            throw new NotImplementedException();
        }

        public Task Faulted<TException>(BehaviorExceptionContext<EposState, EposRequest, TException> context, Behavior<EposState, EposRequest> next) where TException : Exception
        {
            throw new NotImplementedException();
        }

        public void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }
    }

    public class EposResponseActivity : Activity<EposState, EposResponse>
    {
        private readonly IEposClientService epos;
        private readonly ILogger<EposResponseActivity> logger;

        public EposResponseActivity(
            IEposClientService epos,
            ILogger<EposResponseActivity> logger)
        {
            this.epos = epos;

            this.logger = logger;
        }

        public void Accept(StateMachineVisitor visitor)
        {

        }

        public async Task Execute(BehaviorContext<EposState, EposResponse> context, Behavior<EposState, EposResponse> next)
        {
            if (context.TryGetPayload(out SagaConsumeContext<EposState, EposResponse> payload))
            {
                this.logger.LogInformation("Activity being hit: " + context.Data.TaskId);
            }

            await next.Execute(context);
        }

        public Task Faulted<TException>(BehaviorExceptionContext<EposState, EposResponse, TException> context, Behavior<EposState, EposResponse> next)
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
