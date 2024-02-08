namespace Light.Easy.Epos.Web
{
    using System;
    using System.Collections.Concurrent;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using MassTransit;

    public class EposManager
    {
        private static readonly ConcurrentQueue<object> Queue = new ConcurrentQueue<object>();
        private readonly RedisDictionaryService redisDictionaryService;
        private readonly IBus bus;
        private readonly ICache cache;

        public EposManager(IBus bus, ICache cache)
        {
            this.bus = bus;
            this.redisDictionaryService = new RedisDictionaryService(cache);
        }

        public async void Push(object item)
        {
            Queue.Enqueue(item);
            this.PublishQueueUpdatedEvent("Pushed");
            await redisDictionaryService.IncrementKeyValue("easy4-epos-0");
        }

        public async void Pop()
        {
            if (!Queue.TryDequeue(out _))
                return;

            this.PublishQueueUpdatedEvent("Popped");
            await redisDictionaryService.DecrementKeyValue("easy4-epos-0");
        }

        private async void PublishQueueUpdatedEvent(string operation)
        {
            QueueUpdatedEvent queueUpdatedEvent = new QueueUpdatedEvent
            {
                MachineName = Environment.MachineName,
                QueueLength = Queue.Count,
                Operation = operation
            };

            await this.bus.Publish(queueUpdatedEvent);
        }
    }

    public class QueueUpdatedEvent
    {
        public string MachineName { get; set; }

        public int QueueLength { get; set; }

        public string Operation { get; set; } // "Pushed" or "Popped"
    }

    public class QueueUpdatedEventConsumer : IConsumer<QueueUpdatedEvent>
    {
        public async Task Consume(ConsumeContext<QueueUpdatedEvent> context)
        {
            var eventMessage = context.Message;
            System.Diagnostics.Debug.Write($"Operation: {eventMessage.Operation}, MachineName: {eventMessage.MachineName}, QueueLength: {eventMessage.QueueLength}");
        }
    }
}
