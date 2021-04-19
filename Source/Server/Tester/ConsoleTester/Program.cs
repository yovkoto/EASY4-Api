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

    public class Program : ProgramBase
    {
        public static Microsoft.Extensions.Hosting.IHost host;
        public static IConfiguration configuration;

        static void Main(string[] args)
        {
            Program.configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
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
                           await new WebLogTester().Run(host.Services);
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
                    services
                            .AddMassTransit(mt =>
                            {
                                mt.AddBus(context =>
                                {
                                    IMessageDataRepository messageDataRepository = new InMemoryMessageDataRepository();
                                    IBusControl bus = null;

                                    bus = Bus.Factory.CreateUsingAzureServiceBus(cfg =>
                                    {
                                        cfg.UseMessageData(messageDataRepository);

                                        AzureActiveDirectoryTokenProvider.AuthenticationCallback authCallback = async (audience, authority, state) =>
                                        {
                                            IConfidentialClientApplication app = ConfidentialClientApplicationBuilder.Create("94a82307-893d-4464-93d5-6d6734c92c1b")
                                                            .WithAuthority(authority)
                                                            .WithClientSecret("I.yi9KVOLm.b78CE22.aEH0SE3iM4~kxCs")
                                                            .Build();

                                            var serviceBusAudience = new Uri("https://servicebus.azure.net");

                                            var authResult = await app.AcquireTokenForClient(new string[] { $"{serviceBusAudience}/.default" }).ExecuteAsync();

                                            return authResult.AccessToken;
                                        };

                                        var settings = new HostSettings
                                        {
                                            ServiceUri = new Uri("sb://easy4-test.servicebus.windows.net"),
                                            TokenProvider = TokenProvider.CreateAzureActiveDirectoryTokenProvider(authCallback, $"https://login.windows.net/47268b01-9439-4202-a7c9-7978674507ec")
                                        };

                                        cfg.Host(settings);

                                      // cfg.UsePublishFilter(typeof(PublishAuthHeaderFilter<>), context);
                                      // cfg.UseConsumeFilter(typeof(ConsumerAuthHeaderFilter<>), context);

                                      cfg.UseHealthCheck(context);

                                        cfg.UseDelayedExchangeMessageScheduler();
                                        cfg.UseInMemoryOutbox();
                                        cfg.ConfigureEndpoints(context);
                                    });

                                    return bus;
                                });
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
