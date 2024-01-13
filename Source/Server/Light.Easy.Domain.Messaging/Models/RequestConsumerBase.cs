namespace Light.Easy.Domain.Messaging.Models
{
    using Light.Easy.Domain.Common.Context;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public class RequestConsumerBase<T>
        where T : class
    {
        private readonly ILogger logger;

        public RequestConsumerBase(ILogger logger)
        {
            this.logger = logger;
        }

        protected void Log(ConsumeContext<T> context)
        {
            this.logger.LogDebug($"Consume {this.GetType().Name}: {ContainerContext.Current.Configuration.AppKey}");
        }
    }
}
