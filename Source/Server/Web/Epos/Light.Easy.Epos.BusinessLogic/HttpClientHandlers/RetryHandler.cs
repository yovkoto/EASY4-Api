namespace Light.Easy.Epos.BusinessLogic.HttpClientHandlers
{
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public class RetryHandler : DelegatingHandler
    {
        // Strongly consider limiting the number of retries - "retry forever" is
        // probably not the most user friendly way you could respond to "the
        // network cable got pulled out."
        private const byte MaxRetries = 3;
        private const byte RetryDelaySecs = 2;

        public RetryHandler(HttpMessageHandler innerHandler)
            : base(innerHandler)
        { }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            HttpResponseMessage response = null;
            for (int i = 0; i < MaxRetries; i++)
            {
                try
                {
                    response = await base.SendAsync(request, cancellationToken);
                }
                catch
                {
                    if (i == MaxRetries - 1)
                    {
                        throw;
                    }

                    await Task.Delay(RetryDelaySecs * 1000);
                    continue;
                }

                break;
            }

            return response;
        }
    }
}
