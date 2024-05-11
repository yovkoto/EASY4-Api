namespace Light.Easy.Essentials.Epos.BusinessLogic
{
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Security;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common;

    public abstract class EposRequestConsumerBase<T> : RequestConsumerBase<T>, IConsumer<T>
        where T : class
    {
        private readonly ILogger logger;

        public EposRequestConsumerBase(ILogger logger) : base(logger)
        {
            this.logger = logger;
        }

        public abstract Task Consume(ConsumeContext<T> context);
        
        /// <summary>
        /// Creates simple reaction based on the typed params.
        /// </summary>
        /// <typeparam name="TObject"></typeparam>
        /// <typeparam name="TTarget"></typeparam>
        /// <returns></returns>
        protected OperationReaction CreateReaction<TObject, TTarget>()
        {
            return new OperationReaction
            {
                Type = EOperationResponse.Bus,
                TypeConsumer = typeof(TObject).GetShortTypeName(),
                Url = Constants.Parameters.QueueColon + typeof(TTarget).FullName
            };
        }
    }
}
