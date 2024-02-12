namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using MassTransit;

    public class EposService : IEposService
    {
        private static readonly ConcurrentQueue<object> Queue = new ConcurrentQueue<object>();
        private readonly IEposLoadService eposLoadManager;
        private readonly IBus bus;

        public EposService(IBus bus, ICache cache)
        {
            this.bus = bus;
            this.eposLoadManager = new EposLoadService(cache);
        }

        public async void Push(object item)
        {
            Queue.Enqueue(item);
            this.PublishQueueUpdatedEvent("Pushed");

            KeyValuePair<string, int> eposWithLeastLoad = await this.eposLoadManager.GetEposClientWithLeastLoad();
            await this.eposLoadManager.IncrementKeyValue(eposWithLeastLoad.Key);
        }

        public async void Pop(string eposClientName)
        {
            if (!Queue.TryDequeue(out _))
                return;

            PublishQueueUpdatedEvent("Popped");

            KeyValuePair<string, int> eposClient = await this.eposLoadManager.KeyValue(eposClientName);
            await this.eposLoadManager.DecrementKeyValue(eposClient.Key);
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
