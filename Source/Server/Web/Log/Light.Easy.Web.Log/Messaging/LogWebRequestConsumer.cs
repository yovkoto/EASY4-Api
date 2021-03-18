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

    public class LogWebRequestConsumer : IConsumer<LogWebRequest>
    {
        private readonly IBus bus;
        private readonly ILogWebRequestService repository;

        public LogWebRequestConsumer(IBus bus, ILogWebRequestService repository)
        {
            this.bus = bus;
            this.repository = repository;
        }

        public Task Consume(ConsumeContext<LogWebRequest> context)
        {
            Console.WriteLine($"Logger:WebRequest for {context.Message.username}");

            try
            {
                this.repository.Add(context.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

            return null;
        }
    }
}
