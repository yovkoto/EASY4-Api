namespace ConsoleTester.Tests
{
    using System;
    using System.Threading.Tasks;
    using Azure.Messaging.ServiceBus;
    using Light.Easy.Domain.Shared.Messaging;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using Newtonsoft.Json;

    internal class WebLogTester
    {
        private readonly IBus bus;

        public WebLogTester(IBus bus)
        {
            this.bus = bus;
        }

        public async Task Run()
        {
            await this.bus.Publish(new LogWebRequest()
            {
                Container = "ConsoleTester",
                Changed = DateTime.Now,
                Started = DateTime.Now,
                Ended = DateTime.Now,
                Username = "None",
                Request = "test request"
            });
        }

        public async Task Run1()
        {
            var client = new ServiceBusClient("Endpoint=sb://easy4-test.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=9jyhQ+E5NjHDtvRCq9/w/49j1velWs+hb4armb4gKO4=");

            var payload = new LogWebRequest()
            {
                Container = "CM-Kyci",
                Changed = DateTime.Now,
                Started = DateTime.Now,
                Ended = DateTime.Now,

                // Username = "None",
                Request = "test request"
            };

            var massTranWrappedMsg = new
            {
                messageId = "78ec0000-30b5-3c2c-42bc-08d974572059",
                conversationId = "78ec0000-30b5-3c2c-4533-08d974572059",
                sourceAddress = "sb://easy4-test.servicebus.windows.net/KYCILAPTOPNEWw_ConsoleTester_bus_yyyoyyyxieyyuyg7bdczeawafu?autodelete=300",
                destinationAddress = "sb://easy4-test.servicebus.windows.net/light.easy.web.log.messaging.logwebrequestconsumer",
                messageType = new string[]
                {
                    "urn:message:Light.Easy.Web.Log.Domain:LogWebRequest",
                    "urn:message:Light.Easy.Web.Log.Domain:LogEntityBase",
                    "urn:message:Light.Easy.Domain.Data.Base:BaseEntity[[System:Int32]]"
                },
                message = new
                {
                    changed = "2021-09-10T10:24:37.971Z",
                    started = "2021-09-10T10:24:37.971Z",
                    ended = "2021-09-10T10:24:37.971Z",
                    parentId = "3fa85f64-5717-4562-b3fc-2c963f66afa6",
                    container = "string",
                    username = "CM_KYCI",
                    request = "string",
                    response = "string",
                    requestHeaders = "string",
                    responseHeaders = "string",
                    method = "string",
                    detailCode = "string",
                    url = "string"
                },
                sentTime = "2021-09-10T13:55:00.2940092Z",
                headers = new { },

                // {
                //    "MT-Activity-Id =  " | b7219522 - 461df1f1e66c762b.1."
                // },
                host = new
                {
                    machineName = "KYCILAPTOPNEW",
                    processName = "ConsoleTester",
                    processId = 28140,
                    assembly = "ContractManager.WebApi.Host",
                    assemblyVersion = "1.0.0.0",
                    frameworkVersion = "3.1.13",
                    massTransitVersion = "7.2.2.0",
                    operatingSystemVersion = "Microsoft Windows NT 10.0.19042.0"
                }
            };

            var data = JsonConvert.SerializeObject(massTranWrappedMsg);

            var message = new ServiceBusMessage(data)
            {
                ContentType = "application/vnd.masstransit+json",
                MessageId = Guid.NewGuid().ToString()
            };

            Console.WriteLine(message.ToString());

            string _queueName = "light.easy.web.log.messaging.logwebrequestconsumer";
            var sender = client.CreateSender(_queueName);
            await sender.SendMessageAsync(message);
        }

        internal async Task LogJournal()
        {
            var journal = new JournalBusRequest()
            {
                Container = "ConsoleTester",
                Username = "None",
                Text = "test from ConsoleTester"
            };
            await this.bus.Publish(journal);
        }
    }
}
