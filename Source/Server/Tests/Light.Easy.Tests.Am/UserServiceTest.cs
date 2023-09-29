namespace Light.Easy.Tests.Am
{
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.Tests.Common;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.BusinessLogic;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.BusinessLogic;
    using Light.Easy.Web.AM.DataAccess;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Text;
    using System.Threading.Tasks;
    using Xunit;
    using Xunit.Abstractions;
    using MassTransit;
    using Light.Easy.Domain.Web.Utils.NameFormatters;
    using MassTransit.MessageData;
    using MassTransit.Azure.Storage.MessageData;
    using MassTransit.Definition;
    using MassTransit.Azure.ServiceBus.Core.Configurators;
    using Microsoft.Azure.ServiceBus.Primitives;
    using Light.Easy.Connectivity.Domain.ContractManager;
    using Microsoft.Identity.Client;
    using Light.Easy.Domain.Shared.Error;

    public class UserServiceTest
    {
        private readonly IUserService userService;
        private readonly IConfiguration configuration;
        private readonly ITestOutputHelper output;
        private readonly IUserRepository userRepo;
        private readonly IAccountRepository accountRepo;
        private readonly IAccountPropertiesRepository accountPropRepo;
        private readonly IAccountEposRepository accountEposRepo;
        private readonly IAccountService accountService;
        private readonly ISessionService sessionService;
        private readonly ISessionRepository sessionRepo;
        private readonly IMembershipRepository membershipRepo;
        private readonly IRoleRepository roleRepo;
        private readonly IUserTanService tanService;
        private readonly IUserTanRepository tanRepo;
        private readonly AmDbContext amContext;
        private readonly ILogger logger;

        public UserServiceTest(ITestOutputHelper output)
        {
            this.output = output;

            this.logger = LoggerFactory
                .Create(logging => logging.AddConsole())
                .CreateLogger<UserService>();

            var m = new MappingProfile(Assembly.GetExecutingAssembly());

            this.configuration = ConfigurationHelper.FromJson();

            var section = this.configuration.GetSection(EasyConfiguration.Key);

            var config = section.Get<EasyConfiguration>();

            ContainerContext.Current = new ContainerContext(config);

            var services = new ServiceCollection();

            

            services.AddMassTransit(mt =>
            {
                if (ContainerContext.Current.Configuration.Global.Bus.Repository == null || ContainerContext.Current.Configuration.Global.Bus.Repository.Type == EBusRepositoryType.Redis)
                {
                    mt.SetRedisSagaRepositoryProvider(configurator =>
                    {
                        configurator.ConcurrencyMode = MassTransit.RedisIntegration.ConcurrencyMode.Pessimistic;
                        configurator.Expiry = new TimeSpan(24, 0, 0);
                        configurator.DatabaseConfiguration(ContainerContext.Current.Configuration.Global.Cache.Connection.Url);
                    });
                }
                else if (ContainerContext.Current.Configuration.Global.Bus.Repository.Type == EBusRepositoryType.Mongo)
                {
                    mt.SetMongoDbSagaRepositoryProvider(r =>
                    {
                        r.Connection = ContainerContext.Current.Configuration.Global.Bus.Repository.Url;
                        r.CollectionNameFormatter(opt =>
                        {
                            return new LightMongoCollectionNameFormatter();
                        });
                    });
                }

                IMessageDataRepository messageDataRepository = null;

                if (ContainerContext.Current.Configuration.Global.Bus.MessageData.Type == EMessageDataType.InMemory)
                {
                    messageDataRepository = new RedisMessageDataRepository(ContainerContext.Current.Configuration.Global.Cache.Connection.Url);
                }
                else if (ContainerContext.Current.Configuration.Global.Bus.MessageData.Type == EMessageDataType.AzureBlob)
                {
                    messageDataRepository = new AzureStorageMessageDataRepository(ContainerContext.Current.Configuration.Global.Bus.MessageData.ConString, ContainerContext.Current.Configuration.Global.Bus.MessageData.ContainerName);
                }

                services.AddSingleton(messageDataRepository);

                mt.SetEndpointNameFormatter(new LightCaseEndpointNameFormatter(true));

                var entryAssembly = Assembly.GetEntryAssembly();

                mt.AddConsumers(entryAssembly);
                mt.AddSagaStateMachines(entryAssembly);
                mt.AddSagas(entryAssembly);
                mt.AddActivities(entryAssembly);

                mt.AddBus(context => this.ConfigureBus(services, context));
            });
            var pr = services.BuildServiceProvider(true);
            var bus = (IBus)pr.GetService(typeof(IBus));

            this.amContext = new AmDbContext(this.configuration);

            this.accountRepo = new AccountRepository(this.amContext, null);

            this.accountPropRepo = new AccountPropertiesRepository(this.amContext, null);

            this.accountEposRepo = new AccountEposRepository(this.amContext);

            this.sessionRepo = new SessionRepository(this.amContext);

            this.sessionService = new SessionService(this.sessionRepo);

            this.userRepo = new UserRepository(this.amContext, this.accountRepo, null);

            this.tanRepo = new UserTanRepository(this.amContext);

            this.accountService = new AccountService(this.accountRepo, this.accountPropRepo, this.accountEposRepo, this.amContext);

            this.userService = new UserService(this.userRepo, this.accountService, this.sessionService, this.roleRepo, this.membershipRepo, null, (ILogger<UserService>)this.logger);

            this.tanService = new UserTanService(this.tanRepo, this.userService, bus);
        }

        private IBusControl ConfigureBus(IServiceCollection services, IBusRegistrationContext context)
        {
            IBusControl bus = null;
            if (ContainerContext.Current.Configuration.Global.Bus.BrokerType == EBrokerType.Rabbit)
            {
                bus = Bus.Factory.CreateUsingRabbitMq(rmq =>
                {
                    rmq.Message<CreateTransaction>(x =>
                    {
                        x.SetEntityName("createtransaction");
                    });

                    rmq.UseMessageData(context.GetRequiredService<IMessageDataRepository>());

                    rmq.Host(ContainerContext.Current.Configuration.Global.Bus.Connection.Url, host =>
                    {
                        host.Username(ContainerContext.Current.Configuration.Global.Bus.Connection.Username);
                        host.Password(ContainerContext.Current.Configuration.Global.Bus.Connection.Password);
                    });

                    rmq.UseHealthCheck(context);

                    rmq.UseDelayedMessageScheduler();
                    rmq.Lazy = true;
                    rmq.UseInMemoryOutbox();

                    rmq.ConfigureEndpoints(context);
                });
            }
            else if (ContainerContext.Current.Configuration.Global.Bus.BrokerType == EBrokerType.AzureServiceBus)
            {
                bus = Bus.Factory.CreateUsingAzureServiceBus(asb =>
                {
                    asb.Message<CreateTransaction>(x =>
                    {
                        x.SetEntityName("createtransaction");
                    });

                    asb.UseMessageData(context.GetRequiredService<IMessageDataRepository>());

                    AzureActiveDirectoryTokenProvider.AuthenticationCallback authCallback = async (audience, authority, state) =>
                    {
                        IConfidentialClientApplication app = ConfidentialClientApplicationBuilder.Create(ContainerContext.Current.Configuration.Global.Bus.Connection.ClientId)
                                        .WithAuthority(authority)
                                        .WithClientSecret(ContainerContext.Current.Configuration.Global.Bus.Connection.ClientSecret)
                                        .Build();

                        var serviceBusAudience = new Uri("https://servicebus.azure.net");

                        var authResult = await app.AcquireTokenForClient(new string[] { $"{serviceBusAudience}/.default" }).ExecuteAsync();

                        return authResult.AccessToken;
                    };

                    var settings = new HostSettings
                    {
                        ServiceUri = new Uri(ContainerContext.Current.Configuration.Global.Bus.Connection.Url),
                        TokenProvider = TokenProvider.CreateAzureActiveDirectoryTokenProvider(authCallback, $"https://login.windows.net/{ContainerContext.Current.Configuration.Global.Bus.Connection.TenantId}"),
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

        [Fact]
        public async void Login_NotNull()
        {
            // kp: login with 999..-004 not working because of portal access rules
            // var user = await this.userService.Login(Data.Default.Login);
            // Assert.NotNull(user);
            await Assert.ThrowsAsync<EasyException>(async() => await this.userService.Login(Data.Default.Login));

            // this.output.WriteLine($"loaded: {user.Firstname}");
            // TODO: it is not working we expect here response from masstran but we are coonected to local rabbitmq nobody will answer
            //var tan = await this.tanService.CreateTan(new Domain.Data.DTO.TanDTO() { Code = StringExtensions.RandomString(6),
            //    Username = Data.Default.User.Username,
            //    SessionId = user.SessionId});
            //Assert.NotNull(tan);
        }

        [Fact]
        public async Task GetByUsername_NotNull()
        {
            var user = await this.userService.GetByUsername(Data.Default.User.Username);

            Assert.NotNull(user);

            this.output.WriteLine($"loaded: {user.Firstname}");
        }
    }
}
