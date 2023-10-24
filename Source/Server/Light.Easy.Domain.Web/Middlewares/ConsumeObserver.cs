namespace Light.Easy.Domain.Web.Middlewares
{
    using System;
    using System.Threading.Tasks;
    using MassTransit;
    using Serilog;

    public class ConsumeObserver : IConsumeObserver
    {
        public Task ConsumeFault<T>(ConsumeContext<T> context, Exception exception)
            where T : class
        {
            Log.Logger.Information($"Consume fault: {context.Message}, Exception: {exception.Message}");

            return Task.CompletedTask;
        }

        public Task PostConsume<T>(ConsumeContext<T> context)
            where T : class
        {
            Log.Logger.Information($"Post-consume: {context.Message}");

            return Task.CompletedTask;
        }

        public Task PreConsume<T>(ConsumeContext<T> context)
            where T : class
        {
            Log.Logger.Information($"Pre-consume: {context.Message}");

            return Task.CompletedTask;
        }
    }
}
