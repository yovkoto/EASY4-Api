namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using System.IO;
    using System.Threading.Tasks;
    using Automatonymous;
    using GreenPipes;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Model;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using Light.Easy.Essentials.Epos.Domain.Web;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public abstract class EposActivity<TState, T> : Activity<TState, T>
    {
        public EposActivity(
            IEposClientService epos,
            ILogger<EposActivity<TState, T>> logger,
            IEposCacheService eposCache,
            IBus bus,
            IMongoService mongo)
        {
            this.Epos = epos;

            this.Logger = logger;

            this.EposCache = eposCache;

            this.Bus = bus;

            this.Mongo = mongo;
        }

        public abstract void Accept(StateMachineVisitor visitor);

        public abstract Task Execute(BehaviorContext<TState, T> context, Behavior<TState, T> next);

        public abstract Task Faulted<TException>(BehaviorExceptionContext<TState, T, TException> context, Behavior<TState, T> next)
            where TException : Exception;

        public abstract void Probe(ProbeContext context);

        protected void Hit()
        {
            System.Diagnostics.Trace.WriteLine("Hit: " + this.GetType().Name);
        }

        protected IBus Bus { get; set; }

        protected IEposClientService Epos { get; set; }

        protected ILogger<EposActivity<TState, T>> Logger { get; set; }

        protected IEposCacheService EposCache { get; set; }

        protected IMongoService Mongo { get; set; }
    }

    /// <summary>
    /// Will take care of issuing the epos xml request.
    /// </summary>
    public class EposRequestActivity : EposActivity<EposState, EposRequestItem>
    {
        public EposRequestActivity(
            IEposClientService epos,
            ILogger<EposActivity<EposState, EposRequestItem>> logger,
            IEposCacheService eposCache,
            IBus bus)
            : base(epos, logger, eposCache, bus, null)
        {
        }

        public override void Accept(StateMachineVisitor visitor)
        {

        }

        public override async Task Execute(BehaviorContext<EposState, EposRequestItem> context, Behavior<EposState, EposRequestItem> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<EposState, EposCacheItem> payload))
            {
                this.Logger.LogInformation(Light.Easy.Domain.Common.Messages.Log.GetActivity(context.Data.TaskId));
            }

            await this.EposCache.Save<EposRequestItem>(context.Data);

            await this.Epos.SendAsync(new EposFile()
            {
                Content = context.Data.Request.Unwrap().ToXml(),
                Id = context.Data.TaskId,
                Filename = $"{context.Data.TaskId}{Constants.FileExtension.DotXml}",
                IsLegacy = false
            });

            await next.Execute(context);
        }

        public override Task Faulted<TException>(BehaviorExceptionContext<EposState, EposRequestItem, TException> context, Behavior<EposState, EposRequestItem> next)
        {
            return next.Faulted(context);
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
            ILogger<EposActivity<EposState, EposResponseItem>> logger,
            IEposCacheService eposCache,
            IBus bus)
            : base(epos, logger, eposCache, bus, null)
        {
        }

        public override void Accept(StateMachineVisitor visitor)
        {
        }

        public override async Task Execute(BehaviorContext<EposState, EposResponseItem> context, Behavior<EposState, EposResponseItem> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<EposState, EposResponseItem> payload))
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
    /// This activity will take care of the final operations and transportation of the response.
    /// </summary>
    public class EposFinalizeActivity : EposActivity<EposState, EposDoneItem>
    {
        public EposFinalizeActivity(
            IEposClientService epos,
            ILogger<EposActivity<EposState, EposDoneItem>> logger,
            IEposCacheService eposCache,
            IBus bus,
            IMongoService mongo)
            : base(epos, logger, eposCache, bus, mongo)
        {
        }

        public override void Accept(StateMachineVisitor visitor)
        {
        }

        public override async Task Execute(BehaviorContext<EposState, EposDoneItem> context, Behavior<EposState, EposDoneItem> next)
        {
            this.Hit();

            if (context.TryGetPayload(out SagaConsumeContext<EposState, EposDoneItem> payload))
            {
                this.Logger.LogInformation(Light.Easy.Domain.Common.Messages.Log.GetActivity(context.Data.TaskId));
            }

            using (var svc = EasyOperationService.FromDatabase(this.Mongo, context.Data.OperationId))
            {
                await svc.Current.ReactAsync(this.Bus, context.Data);
            }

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
