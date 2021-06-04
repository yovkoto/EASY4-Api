namespace Light.Easy.Web.Log.Messaging
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Shared.Messaging;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Extensions;

    public class LogJournalConsumer : IConsumer<JournalBusRequest>
    {
        private readonly IBus bus;
        private readonly ILogJournalService repository;
        private readonly ILogger<LogJournalConsumer> logger;

        public LogJournalConsumer(IBus bus, 
            ILogJournalService repository,
            ILogger<LogJournalConsumer> logger)
        {
            this.bus = bus;
            this.repository = repository;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<JournalBusRequest> context)
        {
            this.logger.LogInformation($"Logger:Journal for {context.Message.username}");

            this.repository.Add(MappingProfile.MapperInstance.Map<LogJournal>(context.Message));

            try
            {
                var container = ContainerContext.Current.Configuration.GetContainer(Constants.Containers.Easy3);

                var res = NetHelper.Run(new NetRequest()
                {
                    Url = NetPath.Combine(container.Url, "e4/journal/notify"),
                    Method = System.Net.Http.HttpMethod.Post,
                    Data = context.Message,
                    Headers = new Dictionary<string, string>() {
                        { Constants.Security.Authorization, FromConsumerContext(context) }
                    }
                });
            }
            catch (Exception e)
            {
                this.logger.LogError(e.ToDetailedString());
            }

            //return null;
        }

        public static string FromConsumerContext(ConsumeContext context)
        {
            return context.Headers.Get<string>(Constants.Security.Token);
        }
    }
}
