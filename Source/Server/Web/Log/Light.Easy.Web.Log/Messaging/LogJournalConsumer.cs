namespace Light.Easy.Web.Log.Messaging
{
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class LogJournalConsumer : IConsumer<LogJournal>
    {
        private readonly IBus bus;
        private readonly ILogJournalService repository;

        public LogJournalConsumer(IBus bus, ILogJournalService repository)
        {
            this.bus = bus;
            this.repository = repository;
        }

        public Task Consume(ConsumeContext<LogJournal> context)
        {
            Console.WriteLine($"Logger:WebRequest for {context.Message.username}");

            this.repository.Add(context.Message);

            return null;
        }
    }
}
