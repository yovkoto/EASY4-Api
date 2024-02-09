namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using MassTransit;

    public class EposService
    {

        private static readonly ConcurrentQueue<object> Queue = new ConcurrentQueue<object>();
        private readonly EposLoadService eposLoadManager;
        private readonly IBus bus;
        private readonly ICache cache;

        public EposService(IBus bus, ICache cache)
        {
            this.bus = bus;
            this.cache = cache;
            this.eposLoadManager = new EposLoadService(cache);
        }

        public async void Push(object item)
        {
            Queue.Enqueue(item);
            this.PublishQueueUpdatedEvent("Pushed");

            KeyValuePair<string, int> eposWithLeastLoad = await eposLoadManager.GetEposClientWithLeastLoad();
            await eposLoadManager.IncrementKeyValue(eposWithLeastLoad.Key);
        }

        public async void Pop()
        {
            if (!Queue.TryDequeue(out _))
                return;

            this.PublishQueueUpdatedEvent("Popped");

            KeyValuePair<string, int> eposClient = await eposLoadManager.KeyValue("easy-epos-0");
            await eposLoadManager.DecrementKeyValue(eposClient.Key);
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
        public string MachineName { get; set; } // Environment.MachineName

        public int QueueLength { get; set; } // Length of each queue in the pod

        public string Operation { get; set; } // "Pushed" or "Popped"
    }

    public class QueueUpdatedEventConsumer : IConsumer<QueueUpdatedEvent>
    {
        public Task Consume(ConsumeContext<QueueUpdatedEvent> context)
        {
            QueueUpdatedEvent eventMessage = context.Message;
            System.Diagnostics.Debug.Write($"Operation: {eventMessage.Operation}, MachineName: {eventMessage.MachineName}, QueueLength: {eventMessage.QueueLength}");
            return Task.CompletedTask;
        }
    }
}
