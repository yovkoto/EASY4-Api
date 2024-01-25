namespace Light.Easy.Domain.Shared.Messaging.Consumers
{
    using GreenPipes;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using MassTransit.Definition;
    using Light.Easy.Domain.Common.Extensions;

    public class BaseConsumerDefinition<T> : ConsumerDefinition<T>
        where T : class, IConsumer
    {
        public BaseConsumerDefinition()
            : this(typeof(T).FullName.ToLower()) { }

        public BaseConsumerDefinition(string endpointName, int threadsCount = 3)
        {
            System.Diagnostics.Trace.WriteLine($"{typeof(T).Name} / {endpointName}");

            this.EndpointName = endpointName;

            this.ConcurrentMessageLimit = threadsCount;
        }

        protected virtual int RetryCount => 3;

        protected virtual int RetryInterval => 3_000;

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<T> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(this.RetryCount, this.RetryInterval));

            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }
}
