namespace Light.Easy.Web.Log.Messaging
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Messaging;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class LogJournalConsumer : IConsumer<JournalBusRequest>
    {
        private readonly IBus bus;
        private readonly ILogJournalService repository;

        public LogJournalConsumer(IBus bus, ILogJournalService repository)
        {
            this.bus = bus;
            this.repository = repository;
        }

        public Task Consume(ConsumeContext<JournalBusRequest> context)
        {
            Console.WriteLine($"Logger:Journal for {context.Message.username}");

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
            catch 
            { }

            return null;
        }

        public static string FromConsumerContext(ConsumeContext context)
        {
            return context.Headers.Get<string>(Constants.Security.Token);
        }
    }
}
