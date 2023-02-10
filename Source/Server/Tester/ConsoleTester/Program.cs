namespace ConsoleTester
{
    using Azure.Messaging.ServiceBus;
    using Bibeto.Sql.Bulk;
    using ConsoleTester.Tests;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.EntityFrameworkCore;
    using Newtonsoft.Json;
    using System;
    using System.Threading.Tasks;
    using System.Linq;
    using Light.Easy.Osf.BusinessLogic;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Web.Am.Domain;

    public class Program : ProgramBase
    {
        internal static IServiceProvider serviceProvider;
        public static Microsoft.Extensions.Hosting.IHost host;
        public static IConfiguration configuration;

        public class Cont
        { 
            public List<Some> all { get; set; }
        }

        public class Some
        { 
            public string x { get; set; }
        }

        static void Main(string[] args)
        {
            (new Pdf()).Run();

            System.Diagnostics.Trace.WriteLine(EContractSummaryCustomerType.VKD.ToString());

            Program.configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            using Microsoft.Extensions.Hosting.IHost host = CreateHostBuilder(args).Build();

            Program.host = host;

            JsonConvert.DefaultSettings = () => new JsonSerializerSettings
            {
                //Formatting = Formatting.Indented,
                //TypeNameHandling = TypeNameHandling.Objects,
                NullValueHandling = NullValueHandling.Ignore
            };

            // BulkTest();

            //Task.Run(() => MainBase(args));

            //Task.Delay(10 * 1000).Wait();

            //SendAzure().Wait();

            MainAsync();

            host.StartAsync().Wait();

            while (true)
            {
                Task.Delay(2000).Wait();
            }

        }

        private static void BulkTest()
        {
            using var db = new EpmDbContext(configuration);
            //var prod = db.Products.Take(5);

            var con = db.Database.GetDbConnection();
            var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM epm.Product WHERE id > 100";
            con.Open();
            cmd.ExecuteNonQuery();

            Console.WriteLine("Start:" + DateTime.Now.ToString());

            var t = db.Model.FindEntityType("Product");

            var prod = db.Products.ToList();

            foreach (var pr in prod)
            {
                //pr.Demo = DateTime.Now.ToString(Defaults.DateTimeFormatIso);
            }

            for (int i = 0; i < 2000; i++)
            {
                var p = new Product()
                {
                    Name = $"Test {i}",
                    Changed = DateTime.Now
                };


                db.Products.Add(p);
            }

            var tab = (new BulkManager()).Run<Product>(db);

            Console.WriteLine("Inserts " + tab.Inserts.Count);
            Console.WriteLine("Updates " + tab.Updates.Count);

            Console.WriteLine("Finish:" + DateTime.Now.ToString());
            Console.WriteLine("key");
        }

        private static Task MainAsync() => Task.Run(async () =>
           {
               Console.WriteLine(JsonConvert.SerializeObject(new ProcessDTO()));

               while (true)
               {
                   try
                   {
                       Console.Write("Command: ");
                       var cmdArgs = Console.ReadLine().Split();
                       var s = cmdArgs[0];

                       if (s == "c")
                       {
                           await serviceProvider.GetRequiredService<CableTester>().Run();
                       }
                       else if (s == "cache")
                       {
                           await serviceProvider.GetRequiredService<CacheTester>().Run();
                       }
                       else if (s == "o")
                       {
                           await serviceProvider.GetRequiredService<OteloTester>().Run();
                       }
                       else if (s == "b")
                       {
                           // await new BookingTester().Run();
                       }
                       else if (s == "send-test-tran")
                       {
                           SendAzure().Wait();
                       }
                       else if (s == "log")
                       {
                           await serviceProvider.GetRequiredService<WebLogTester>().Run();
                       }
                       else if (s == "log-journal")
                       {
                           await serviceProvider.GetRequiredService<WebLogTester>().LogJournal();
                       }
                       else if (s == "log-cm")
                       {
                           await serviceProvider.GetRequiredService<WebLogTester>().Run1();
                       }
                       else if (s == "cs")
                       {
                           await serviceProvider.GetRequiredService<CsTester>().Run();
                       }
                       else if (s == "token")
                       {
                           Console.WriteLine(EasyPrincipal.GetToken(EasyPrincipal.GetSystem()));
                       }
                       else if (s == "storage-save")
                       {
                           await serviceProvider.GetRequiredService<StorageTester>().Run();
                       }
                       else if (s == "queue-clear")
                       {
                           await serviceProvider.GetRequiredService<QueueCleanerService>().Run(cmdArgs[1], cmdArgs[2]);
                       }
                       else
                       {
                           Console.WriteLine("Command not found.");
                       }
                   }
                   catch (Exception ex)
                   {
                       Console.WriteLine(ex);
                   }
               }
           });

        static async Task SendAzure()
        {
            try
            {
                string connectionString = "Endpoint=sb://easy4-test.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=BlrhQSPsb/OG8WQ+Yyl7w19YxFa5LI4Fp1TpY4pK6aQ=";
                string topicName = "internal.post.transaction";
                //"internal.post.transactionhistory";
                //string msg = "{\"messageType\": [ \"urn:message:MassTransit.Tests:ValueMessage\" ], \"message\": {     \"changed\": \"2021-05-07T08:42:45.21Z\",    \"started\": \"2021-05-07T08:42:45.21Z\",    \"ended\": \"2021-05-07T08:42:45.21Z\",    \"parentId\": \"3fa85f64-5717-4562-b3fc-2c963f66afa6\",    \"container\": \"string\",    \"username\": \"masssssss\",    \"request\": \"string\",    \"response\": \"string\",    \"requestHeaders\": \"string\",    \"responseHeaders\": \"string\",    \"httpCode\": 0,    \"method\": \"string\",    \"detailCode\": \"string\",    \"url\": \"string\"  }}";

                var msg = new ServiceBusModel()
                {
                    Message = new Light.Easy.Connectivity.Domain.ContractManager.CreateTransaction()
                    {
                        Market = "Postpaid",
                        MSISDN = "017712312333",
                        AccountId = "99999999",
                        Stack = "Mobile",
                        ProcessId = Guid.NewGuid(),
                        OrderId = Guid.NewGuid(),
                        Status = "ok",
                        Brand = "vf",
                        ContractId = "123",
                        LastUpdateDateTime = DateTime.Now,
                        TransDateTime = DateTime.Now,
                        CustomerName = "Kyci",
                        UserId = Guid.NewGuid(),
                        TransDisplayName = "test",
                        TransactionTypeId = 1
                    }
                };

                var test = JsonConvert.SerializeObject(msg);

                //var msg1 = new ServiceBusModel()
                //{
                //    Message = new Light.Easy.Connectivity.Domain.ContractManager.PostTransactionHistoryModel() { 
                //        Date = DateTime.Now,
                //        HistoryTypeId = 1,
                //        Text = "Sofia"
                //    }
                //};

                await using (ServiceBusClient client = new ServiceBusClient(connectionString))
                {
                    // create a sender for the topic
                    ServiceBusSender sender = client.CreateSender(topicName);
                    var m = new ServiceBusMessage(JsonConvert.SerializeObject(msg));
                    //m.TimeToLive = TimeSpan.FromMinutes(15);
                    //m.ContentType = "application/json";
                    //m.ContentType = "application/vnd.masstransit+json";
                    for (int i = 0; i < 50; i++)
                    {
                        await sender.SendMessageAsync(m);
                    }

                    //  ServiceBusReceiver receiver = client.CreateReceiver(topicName);
                    //  ServiceBusReceivedMessage receivedMessage = await receiver.ReceiveMessageAsync();

                    // get the message body as a string
                    // string body = receivedMessage.Body.ToString();

                    Console.WriteLine($"Sent a single message to the topic: {topicName}");
                }

                /*
                string connectionString = "Endpoint=sb://easy4-test.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=BlrhQSPsb/OG8WQ+Yyl7w19YxFa5LI4Fp1TpY4pK6aQ=";
                string topicName = "light.easy.web.log.messaging.logwebrequestconsumer";
                string msg = "{\"messageType\": [ \"urn:message:MassTransit.Tests:ValueMessage\" ], \"message\": {     \"changed\": \"2021-05-07T08:42:45.21Z\",    \"started\": \"2021-05-07T08:42:45.21Z\",    \"ended\": \"2021-05-07T08:42:45.21Z\",    \"parentId\": \"3fa85f64-5717-4562-b3fc-2c963f66afa6\",    \"container\": \"string\",    \"username\": \"masssssss\",    \"request\": \"string\",    \"response\": \"string\",    \"requestHeaders\": \"string\",    \"responseHeaders\": \"string\",    \"httpCode\": 0,    \"method\": \"string\",    \"detailCode\": \"string\",    \"url\": \"string\"  }}";

                await using (ServiceBusClient client = new ServiceBusClient(connectionString))
                {
                    // create a sender for the topic
                    ServiceBusSender sender = client.CreateSender(topicName);
                    var m = new ServiceBusMessage(msg);
                    //m.TimeToLive = TimeSpan.FromMinutes(15);
                    //m.ContentType = "application/json";
                    //m.ContentType = "application/vnd.masstransit+json";
                    await sender.SendMessageAsync(m);
                    Console.WriteLine($"Sent a single message to the topic: {topicName}");
                }
                */
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public class ServiceBusModel
        {
            public string[] MessageType { get; set; } = new string[] {
                "urn:message:MassTransit.Tests:ValueMessage"
            };

            public object Message { get; set; }
        }

        //static new IHostBuilder CreateHostBuilder(string[] args)
        //{
        //    var b = Host.CreateDefaultBuilder(args)
        //        .ConfigureServices((context, services) =>
        //        {
        //            var brokerType = configuration.GetValue<EBrokerType>("Easy:Global:Bus:BrokerType");
        //            services
        //                    .AddMassTransit(mt =>
        //                    {
        //                        mt.AddBus(context =>
        //                        {
        //                            // init messagedata repo (for storing big messages -> string, Stream, byte[]
        //                            IMessageDataRepository messageDataRepository = new InMemoryMessageDataRepository();

        //                            string msgDataConStr = configuration.GetValue<string>("Easy:Global:Bus:MessageData:ConString");
        //                            if (!string.IsNullOrEmpty(msgDataConStr))
        //                            {
        //                                messageDataRepository = new AzureStorageMessageDataRepository(msgDataConStr, configuration.GetValue<string>("Easy:Global:Bus:MessageData:ContainerName"));
        //                            }

        //                            IBusControl bus = null;

        //                            if (brokerType == EBrokerType.Rabbit)
        //                            {
        //                                bus = Bus.Factory.CreateUsingRabbitMq(rmq =>
        //                                {
        //                                    rmq.UseMessageData(messageDataRepository);

        //                                    string url = configuration.GetValue<string>("Easy:Global:Bus:Connection:Url");
        //                                    string username = configuration.GetValue<string>("Easy:Global:Bus:Connection:Username");
        //                                    string password = configuration.GetValue<string>("Easy:Global:Bus:Connection:Password");

        //                                    rmq.Host(url, host =>
        //                                    {
        //                                        host.Username(username);
        //                                        host.Password(password);
        //                                    });

        //                                    rmq.UseHealthCheck(context);

        //                                    rmq.UseDelayedExchangeMessageScheduler();
        //                                    rmq.Lazy = true;
        //                                    rmq.UseInMemoryOutbox();
        //                                    rmq.ConfigureEndpoints(context);
        //                                });
        //                            }
        //                            else if (brokerType == EBrokerType.AzureServiceBus)
        //                            {
        //                                bus = Bus.Factory.CreateUsingAzureServiceBus(asb =>
        //                                {
        //                                    asb.UseMessageData(messageDataRepository);

        //                                    string url = configuration.GetValue<string>("Easy:Global:Bus:Connection:Url");
        //                                    string teanantId = configuration.GetValue<string>("Easy:Global:Bus:Connection:TenantId");
        //                                    string clientId = configuration.GetValue<string>("Easy:Global:Bus:Connection:ClientId");
        //                                    string clientSecret = configuration.GetValue<string>("Easy:Global:Bus:Connection:ClientSecret");

        //                                    AzureActiveDirectoryTokenProvider.AuthenticationCallback authCallback = async (audience, authority, state) =>
        //                                    {
        //                                        IConfidentialClientApplication app = ConfidentialClientApplicationBuilder.Create(clientId)
        //                                                        .WithAuthority(authority)
        //                                                        .WithClientSecret(clientSecret)
        //                                                        .Build();

        //                                        var serviceBusAudience = new Uri("https://servicebus.azure.net");

        //                                        var authResult = await app.AcquireTokenForClient(new string[] { $"{serviceBusAudience}/.default" }).ExecuteAsync();

        //                                        return authResult.AccessToken;
        //                                    };

        //                                    var settings = new HostSettings
        //                                    {
        //                                        ServiceUri = new Uri(url),
        //                                        TokenProvider = TokenProvider.CreateAzureActiveDirectoryTokenProvider(authCallback, $"https://login.windows.net/{teanantId}")
        //                                    };

        //                                    asb.Host(settings);

        //                                    asb.UseHealthCheck(context);

        //                                    asb.UseServiceBusMessageScheduler();

        //                                    asb.UseInMemoryOutbox();
        //                                    asb.ConfigureEndpoints(context);
        //                                });
        //                            }

        //                            if (bus == null)
        //                            {
        //                                throw new InvalidOperationException("Invalid broker type in configuration.");
        //                            }

        //                            Log.Logger.Information($"Bus started for: console-tester");
        //                            return bus;
        //                        });

        //                        mt.SetInMemorySagaRepositoryProvider();
        //                    });

        //            services.AddMassTransitHostedService();

        //            services.Configure<BlobStorageSettings>(Program.configuration.GetSection(nameof(BlobStorageSettings)));

        //            services.AddScoped<IStorageService, StorageService>();
        //        })
        //      .UseSerilog((ctx, config) =>
        //      {
        //          config.ReadFrom.Configuration(ctx.Configuration);
        //      });

        //    return b;
        //}
    }
}
