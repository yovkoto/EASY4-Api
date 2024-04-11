namespace ConsoleTester.Tests
{
    using System;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using MassTransit;
    using Microsoft.Azure.ServiceBus;

    public class QueueCleanerService
    {
        private readonly IBus bus;
        private IQueueClient queueClient;

        public QueueCleanerService(IBus bus)
        {
            this.bus = bus;
        }

        public async Task Run(string conStr = "connectionString", string queueName = "queue:light.easy.web.log.messaging.logwebrequestconsumer_error")
        {
            try
            {
                this.queueClient = new QueueClient(conStr, queueName, ReceiveMode.PeekLock, RetryPolicy.NoRetry);
                this.RegisterOnMessageHandlerAndReceiveMessages();
                Console.WriteLine("Press enter to stop read messages");
                Console.ReadLine();
            }
            finally
            {
                await this.queueClient.CloseAsync();
            }
        }

        private void RegisterOnMessageHandlerAndReceiveMessages()
        {
            var messageHandlerOptions = new MessageHandlerOptions(this.ExceptionReceivedHandler)
            {
                MaxConcurrentCalls = 10,
                AutoComplete = false
            };
            this.queueClient.RegisterMessageHandler(this.ProcessMessageAsync, messageHandlerOptions);
        }

        private async Task ProcessMessageAsync(Message message, CancellationToken token)
        {
            Console.WriteLine($"Received message: SequenceNumber:{message.SystemProperties.SequenceNumber} Body:{Encoding.UTF8.GetString(message.Body)}");
            await this.queueClient.CompleteAsync(message.SystemProperties.LockToken);
        }

        private Task ExceptionReceivedHandler(ExceptionReceivedEventArgs exceptionReceivedEventArgs)
        {
            Console.WriteLine($"Message handler encountered an exception {exceptionReceivedEventArgs.Exception}.");

            var context = exceptionReceivedEventArgs.ExceptionReceivedContext;

            Console.WriteLine("Exception context for troubleshooting:");
            Console.WriteLine($"- Endpoint: {context.Endpoint}");
            Console.WriteLine($"- Entity Path: {context.EntityPath}");
            Console.WriteLine($"- Executing Action: {context.Action}");
            return Task.CompletedTask;
        }
    }
}
