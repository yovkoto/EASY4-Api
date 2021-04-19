namespace ConsoleTester
{
    using ConsoleTester.Tests;
    using Light.Easy.Core.Storage.Azure.BusinessLogic;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web;
    using MassTransit;
    using MassTransit.Azure.ServiceBus.Core.Configurators;
    using MassTransit.MessageData;
    using Microsoft.Azure.ServiceBus.Primitives;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Identity.Client;
    using Newtonsoft.Json;
    using StackExchange.Redis;
    using System;
    using System.Threading.Tasks;
    using Serilog;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Microsoft.Extensions.Configuration;
    using Light.Easy.Domain.Shared.Configuration;
    using Light.Easy.Domain.Shared.Context;
    using MassTransit.Azure.Storage.MessageData;

    public class Program : ProgramBase
    {
        public static Microsoft.Extensions.Hosting.IHost host;
        public static IConfiguration configuration;

        static void Main(string[] args)
        {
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

            ConfigurationOptions options = new ConfigurationOptions
            {
                AbortOnConnectFail = true,
                SyncTimeout = 3000,
                EndPoints = {
                    { "127.0.0.1:6379" } // or 127.0.0.1 if we run Tester in same docker container like redis we can set "redis" as hostname i think ?
                },
            };

            var con = ConnectionMultiplexer.Connect(options);

            MainAsync();

            host.Run();
        }

        private static Task MainAsync() => Task.Run(async () =>
           {
               while (true)
               {
                   try
                   {
                       Console.Write("Command: ");
                       var s = Console.ReadLine();

                       if (s == "c")
                       {
                           await new CableTester().Run();
                       }
                       else if (s == "o")
                       {
                           await new OteloTester(host.Services.GetRequiredService<IBus>()).Run();
                       }
                       else if (s == "b")
                       {
                           // await new BookingTester().Run();
                       }
                       else if (s == "log")
                       {
                           await new WebLogTester(host.Services.GetRequiredService<IBus>()).Run();
                       }
                       else if (s == "token")
                       {
                           Console.WriteLine(EasyPrincipal.GetToken(EasyPrincipal.GetSystem()));
                       }
                       else if (s == "storage-save")
                       {
                           await new StorageTester(host.Services.GetRequiredService<IBus>()).Run();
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

        static new IHostBuilder CreateHostBuilder(string[] args)
        {
            var b = Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    var brokerType = configuration.GetValue<EBrokerType>("Easy:Global:Bus:BrokerType");
                    services
                            .AddMassTransit(mt =>
                            {
                                mt.AddBus(context =>
                                {
                                    IBusControl bus = null;
                                    if (brokerType == EBrokerType.Rabbit)
                                    {
                                        bus = Bus.Factory.CreateUsingRabbitMq(rmq =>
                                        {
                                            // todo configuration from appsett for messageDataRepo
                                            //IMessageDataRepository messageDataRepository = new InMemoryMessageDataRepository();
                                            //rmq.UseMessageData(messageDataRepository);

                                            var messageDataRepository = new AzureStorageMessageDataRepository(configuration.GetValue<string>("Easy:Global:Bus:MessageData:ConString"), configuration.GetValue<string>("Easy:Global:Bus:MessageData:ContainerName"));
                                            rmq.UseMessageData(messageDataRepository);

                                            string url = configuration.GetValue<string>("Easy:Global:Bus:Connection:Url");
                                            string username = configuration.GetValue<string>("Easy:Global:Bus:Connection:Username");
                                            string password = configuration.GetValue<string>("Easy:Global:Bus:Connection:Password");

                                            rmq.Host(url, host =>
                                            {
                                                host.Username(username);
                                                host.Password(password);
                                            });

                                            rmq.UseHealthCheck(context);

                                            rmq.UseDelayedExchangeMessageScheduler();
                                            rmq.Lazy = true;
                                            rmq.UseInMemoryOutbox();
                                            rmq.ConfigureEndpoints(context);
                                        });
                                    }
                                    else if (brokerType == EBrokerType.AzureServiceBus)
                                    {
                                        bus = Bus.Factory.CreateUsingAzureServiceBus(asb =>
                                        {
                                            var messageDataRepository = new AzureStorageMessageDataRepository(configuration.GetValue<string>("Easy:Global:Bus:MessageData:ConString"), configuration.GetValue<string>("Easy:Global:Bus:MessageData:ContainerName"));
                                            asb.UseMessageData(messageDataRepository);

                                            string url = configuration.GetValue<string>("Easy:Global:Bus:Connection:Url");
                                            string teanantId = configuration.GetValue<string>("Easy:Global:Bus:Connection:TenantId");
                                            string clientId = configuration.GetValue<string>("Easy:Global:Bus:Connection:ClientId");
                                            string clientSecret = configuration.GetValue<string>("Easy:Global:Bus:Connection:ClientSecret");

                                            AzureActiveDirectoryTokenProvider.AuthenticationCallback authCallback = async (audience, authority, state) =>
                                            {
                                                IConfidentialClientApplication app = ConfidentialClientApplicationBuilder.Create(clientId)
                                                                .WithAuthority(authority)
                                                                .WithClientSecret(clientSecret)
                                                                .Build();

                                                var serviceBusAudience = new Uri("https://servicebus.azure.net");

                                                var authResult = await app.AcquireTokenForClient(new string[] { $"{serviceBusAudience}/.default" }).ExecuteAsync();

                                                return authResult.AccessToken;
                                            };

                                            var settings = new HostSettings
                                            {
                                                ServiceUri = new Uri(url),
                                                TokenProvider = TokenProvider.CreateAzureActiveDirectoryTokenProvider(authCallback, $"https://login.windows.net/{teanantId}")
                                            };

                                            asb.Host(settings);

                                            asb.UseHealthCheck(context);

                                            asb.UseServiceBusMessageScheduler();

                                            asb.UseInMemoryOutbox();
                                            asb.ConfigureEndpoints(context);
                                        });
                                    }

                                    if (bus == null)
                                    {
                                        throw new InvalidOperationException("Invalid broker type in configuration.");
                                    }

                                    Log.Logger.Information($"Bus started for: console-tester");
                                    return bus;
                                });

                                mt.SetInMemorySagaRepositoryProvider();
                            });

                    services.AddMassTransitHostedService();

                    services.Configure<BlobStorageSettings>(Program.configuration.GetSection(nameof(BlobStorageSettings)));

                    services.AddScoped<IStorageService, StorageService>();
                })
              .UseSerilog((ctx, config) =>
              {
                  config.ReadFrom.Configuration(ctx.Configuration);
              });

            return b;
        }
    }
}
