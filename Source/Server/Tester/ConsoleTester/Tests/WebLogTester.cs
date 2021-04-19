namespace ConsoleTester.Tests
{
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    using System.Threading.Tasks;

    internal class WebLogTester
    {
        private readonly IBus bus;

        public WebLogTester(IBus bus)
        {
            this.bus = bus;
        }

        public async Task Run()
        {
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
