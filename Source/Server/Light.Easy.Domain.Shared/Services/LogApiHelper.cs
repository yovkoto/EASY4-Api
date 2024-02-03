namespace Light.Easy.Domain.Common.Services
{
    using Light.Easy.Domain.Common.Utils;
    using MassTransit;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// This object will handle automatic api-calls and logs.
    /// </summary>
    public class LogApiService
    {
        private readonly IBus bus;

        public LogApiService(IBus bus)
        {
            this.bus = bus;
        }

        public Task<NetResult> RunAsync(NetRequest request)
        {

        }
    }
}
