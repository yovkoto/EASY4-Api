namespace ConsoleTester.Tests
{
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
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
                Container = "ConsoleTester",
                Changed = DateTime.Now,
                Started = DateTime.Now,
                Ended = DateTime.Now,
                // Username = "None",
                Request = "test request"
            });
        }
    }
}
