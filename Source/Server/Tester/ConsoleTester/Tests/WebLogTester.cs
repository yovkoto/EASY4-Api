using Light.Easy.Web.Log.Domain;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace ConsoleTester.Tests
{
    internal class WebLogTester
    {
        public async Task Run(IServiceProvider services)
        {
            using IServiceScope serviceScope = services.CreateScope();
            IServiceProvider provider = serviceScope.ServiceProvider;

            IBus bus = provider.GetRequiredService<IBus>();

            await bus.Publish(new LogWebRequest()
            {
                container = "ConsoleTester",
                changed = DateTime.Now,
                started = DateTime.Now,
                ended = DateTime.Now,
                username = "None",
                request = "test request"
            });
        }
    }
}
