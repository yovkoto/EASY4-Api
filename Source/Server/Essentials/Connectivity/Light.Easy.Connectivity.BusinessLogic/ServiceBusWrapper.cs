using Azure.Messaging.ServiceBus;
using Light.Easy.Connectivity.Domain.ContractManager;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Light.Easy.Connectivity.BusinessLogic
{
    public class ServiceBusWrapper
    {
        public static class ConnectivityQueues
        {
            public static readonly string ContractManagerTransactionHistory = "internal.post.transactionhistory";
        }

        public static async Task SendAsync(string queue, IList<object> data)
        {
            try
            {
                string connectionString = "Endpoint=sb://easy4-test.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=BlrhQSPsb/OG8WQ+Yyl7w19YxFa5LI4Fp1TpY4pK6aQ=";

                string topicName = queue;

                await using (ServiceBusClient client = new ServiceBusClient(connectionString))
                {
                    ServiceBusSender sender = client.CreateSender(topicName);

                    for (int i = 0; i < data.Count; i++)
                    {
                        var msg = new ServiceBusModel()
                        {
                            Message = data[i]
                        };

                        await sender.SendMessageAsync(new ServiceBusMessage(JsonConvert.SerializeObject(msg)));
                    }

                    Console.WriteLine($"Sent a single message to the topic: {topicName}");
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }

    public class ServiceBusModel
    {
        public string[] MessageType { get; set; } = new string[] {
                "urn:message:MassTransit.Tests:ValueMessage"
            };

        public object Message { get; set; }
    }
}
