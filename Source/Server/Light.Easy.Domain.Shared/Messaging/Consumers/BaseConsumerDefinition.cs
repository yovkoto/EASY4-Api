namespace Light.Easy.Domain.Shared.Messaging.Consumers
{
    using GreenPipes;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using MassTransit.Definition;
    using MassTransit.RabbitMqTransport;
    using RabbitMQ.Client;

    public class BaseConsumerDefinition<T> : ConsumerDefinition<T>
        where T : class, IConsumer
    {
        public BaseConsumerDefinition(string endpointName, int threadsCount = 3)
        {
            this.EndpointName = endpointName;
            this.ConcurrentMessageLimit = threadsCount;
        }

        protected virtual int RetryCount => 3;

        protected virtual int RetryInterval => 3_000;

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<T> consumerConfigurator)
        {
            if (endpointConfigurator is IRabbitMqReceiveEndpointConfigurator rabbit)
            {
                rabbit.ExchangeType = ExchangeType.Topic;
            }

            endpointConfigurator.UseMessageRetry(r => r.Interval(this.RetryCount, this.RetryInterval));

            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }
}
