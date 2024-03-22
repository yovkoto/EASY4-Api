namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using StackExchange.Redis.Extensions.Core.Abstractions;

    public class EposOutputConsumer : EposRequestConsumerBase, IConsumer<IEposOutputMessage>
    {
        public EposOutputConsumer(
            IEposClientService eposClientService,
            ICache cache,
            IRedisDatabase cacheInternalDb,
            ILogger<EposRequestConsumer> logger,
            IEposLoadService loadService,
            IBus bus, IOptionsMonitor<EposSettings> settings)
            : base(eposClientService, cache, cacheInternalDb, logger, loadService, bus, settings)
        {
        }

        public async Task Consume(ConsumeContext<IEposOutputMessage> context)
        {
            string xmlString = Encoding.UTF8.GetString(context.Message.Xml.Value.Result);

            EposBridgeResponse eposBridgeResponse = new EposBridgeResponse
            {
                fileName = !context.Message.FileName.EndsWith(".xml") ? (context.Message.FileName + "xml") : context.Message.FileName,
                xml = xmlString,
                hasError = context.Message.HasError,
                isPdf = context.Message.IsPdf,
            };

            try
            {
                using var client = new HttpClient();
                var contentRaw = new StringContent(JsonConvert.SerializeObject(eposBridgeResponse), Encoding.UTF8, "application/json");
                var response = await client.PostAsync(this.settings.ParserPath, contentRaw);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error: {response.StatusCode}");
                }
                else
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Response received successfully!");
                    Console.WriteLine(responseBody);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception caught: {ex.Message}");
            }
        }

        public class EposBridgeResponse
        {
            public string xml { get; set; }

            public string fileName { get; set; }

            public bool isPdf { get; set; }

            public bool hasError { get; set; }
        }
    }
}
