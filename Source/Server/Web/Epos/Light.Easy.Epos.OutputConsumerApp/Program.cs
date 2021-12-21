namespace Light.Easy.Epos.OutputConsumerApp
{
    using System;
    using System.Collections.Concurrent;
    using System.Diagnostics;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Configuration;
    using MassTransit;
    using MassTransit.Azure.ServiceBus.Core.Configurators;
    using MassTransit.Azure.Storage.MessageData;
    using MassTransit.Definition;
    using MassTransit.MessageData;
    using Microsoft.Azure.ServiceBus.Primitives;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Identity.Client;
    using Serilog;
    using Serilog.Events;

    class Program
    {
        static EasyConfiguration easyConfig;

        internal static ConcurrentDictionary<string, bool> filesInFolder = new ConcurrentDictionary<string, bool>();

        static void Main(string[] args) => MainAsync(args).Wait();

        private static async Task MainAsync(string[] args)
        {
            try
            {
                Log.Logger = new LoggerConfiguration()
               .MinimumLevel.Debug()
               .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
               .Enrich.FromLogContext()
               .WriteTo.Console()
               .CreateLogger();

                await Setup(args);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                throw;
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static async Task Setup(string[] args)
        {
            var isService = !(Debugger.IsAttached || args.Contains("--console"));

            var builder = new HostBuilder()
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    config.AddJsonFile("appsettings.json", optional: false, true);
                    config.AddEnvironmentVariables();

                    if (args != null)
                    {
                        config.AddCommandLine(args);
                    }
                })
                .UseSerilog((ctx, config) =>
                {
                    config.ReadFrom.Configuration(ctx.Configuration)
                    .Enrich.WithProperty("Application", Assembly.GetEntryAssembly().FullName);
                })
                .ConfigureServices((hostContext, services) =>
                {
                    IConfigurationSection section = hostContext.Configuration.GetSection(EasyConfiguration.Key);

                    easyConfig = section.Get<EasyConfiguration>();

                    services.Configure<EasyConfiguration>(section);
                    services.Configure<AppSettings>(hostContext.Configuration.GetSection(nameof(AppSettings)));

                    if (easyConfig.UseBus)
                    {
                        AddMessaging(services);
                    }

                    //services.AddMassTransit(cfg =>
                    //{
                    //    cfg.AddConsumer<EposOutputMessageConsumer>();
                    //    cfg.AddBus(ConfigureBus);
                    //    cfg.AddRequestClient<IsItTime>();
                    //});

                    //services.AddHostedService<MassTransitConsoleHostedService>();
                    //services.AddHostedService<CheckTheTimeService>();

                });

            if (isService)
            {
                await builder.UseWindowsService().Build().RunAsync();
                //await builder.UseSystemd().Build().RunAsync(); // For Linux, replace the nuget package: "Microsoft.Extensions.Hosting.WindowsServices" with "Microsoft.Extensions.Hosting.Systemd", and then use this line instead
            }
            else
            {
                await builder.RunConsoleAsync();
            }
        }

        private static void AddMessaging(IServiceCollection services)
        {
            services
                .AddMassTransit(mt =>
                {
                    mt.SetInMemorySagaRepositoryProvider();

                    IMessageDataRepository messageDataRepository = null;

                    if (easyConfig.Global.Bus.MessageData.Type == EMessageDataType.AzureBlob)
                    {
                        messageDataRepository = new AzureStorageMessageDataRepository(easyConfig.Global.Bus.MessageData.ConString, easyConfig.Global.Bus.MessageData.ContainerName);
                    }

                    services.AddSingleton(messageDataRepository);

                    var entryAssembly = Assembly.GetEntryAssembly();

                    mt.AddConsumers(entryAssembly);
                    mt.AddSagaStateMachines(entryAssembly);
                    mt.AddSagas(entryAssembly);
                    mt.AddActivities(entryAssembly);

                    mt.AddBus(context => ConfigureBus(services, context));

                    mt.SetEndpointNameFormatter(new LightCaseEndpointNameFormatter(true));
                });

            services.AddMassTransitHostedService(true);
        }

        private static IBusControl ConfigureBus(IServiceCollection services, IBusRegistrationContext context)
        {
            IBusControl bus = null;
            if (easyConfig.Global.Bus.BrokerType == EBrokerType.Rabbit)
            {
                bus = Bus.Factory.CreateUsingRabbitMq(rmq =>
                {
                    rmq.UseMessageData(context.GetRequiredService<IMessageDataRepository>());

                    rmq.Host(easyConfig.Global.Bus.Connection.Url, host =>
                    {
                        host.Username(easyConfig.Global.Bus.Connection.Username);
                        host.Password(easyConfig.Global.Bus.Connection.Password);
                    });

                    rmq.UseHealthCheck(context);
                    rmq.UseDelayedMessageScheduler();
                    rmq.Lazy = true;
                    rmq.UseInMemoryOutbox();

                    rmq.ConfigureEndpoints(context);
                });
            }
            else if (easyConfig.Global.Bus.BrokerType == EBrokerType.AzureServiceBus)
            {
                bus = Bus.Factory.CreateUsingAzureServiceBus(asb =>
                {
                    asb.UseMessageData(context.GetRequiredService<IMessageDataRepository>());

                    AzureActiveDirectoryTokenProvider.AuthenticationCallback authCallback = async (audience, authority, state) =>
                    {
                        IConfidentialClientApplication app = ConfidentialClientApplicationBuilder.Create(easyConfig.Global.Bus.Connection.ClientId)
                                        .WithAuthority(authority)
                                        .WithClientSecret(easyConfig.Global.Bus.Connection.ClientSecret)
                                        .Build();

                        var serviceBusAudience = new Uri("https://servicebus.azure.net");

                        var authResult = await app.AcquireTokenForClient(new string[] { $"{serviceBusAudience}/.default" }).ExecuteAsync();

                        return authResult.AccessToken;
                    };

                    var settings = new HostSettings
                    {
                        ServiceUri = new Uri(easyConfig.Global.Bus.Connection.Url),
                        TokenProvider = TokenProvider.CreateAzureActiveDirectoryTokenProvider(authCallback, $"https://login.windows.net/{easyConfig.Global.Bus.Connection.TenantId}"),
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

            return bus;
        }
    }
}
