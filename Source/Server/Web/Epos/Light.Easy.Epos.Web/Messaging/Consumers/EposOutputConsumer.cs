namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.IO;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Linq;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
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
            IBus bus)
            : base(eposClientService, cache, cacheInternalDb, logger, loadService, bus)
        {
        }

        public async Task Consume(ConsumeContext<IEposOutputMessage> context)
        {
            _ = await context.Message.Xml.Value;

            string xmlString = Encoding.UTF8.GetString(context.Message.Xml.Value.Result);
            var content = new StringContent(xmlString, Encoding.UTF8, "application/xml");

            Test1 test1 = new Test1() { fileName = context.Message.FileName, xml = xmlString };

            //var res = Easy.Domain.Common.Utils.NetHelper.Run(new NetRequest
            //{
            //    Method = HttpMethod.Post,
            //    Url = "http://83.169.48.120:8000/upload",
            //    Data = test1,
            //    Headers = new System.Collections.Generic.Dictionary<string, string>
            //                {
            //                    { "content-type", Constants.HttpContentType.ApplicationJson }
            //                }
            //});

            //var test = res;

            try
            {
                using (var client = new HttpClient())
                {
                    var contentRAW = new StringContent(JsonConvert.SerializeObject(test1), Encoding.UTF8, "application/json");
                    var response = await client.PostAsync("http://83.169.48.120:8000/upload", contentRAW);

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
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception caught: {ex.Message}");
            }
        }

    
        public class Test1
        {
            public string xml { get; set; }
            public string fileName { get; set; }
        }
    }
}
