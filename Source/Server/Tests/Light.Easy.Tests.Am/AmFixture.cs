namespace Light.Easy.Tests.Am
{
    using AutoMapper;
    using Light.Easy.Connectivity.Domain.ContractManager;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.Domain.Web.Utils.NameFormatters;
    using Light.Easy.Web.Am.DataAccess;
    using MassTransit;
    using MassTransit.Azure.ServiceBus.Core.Configurators;
    using MassTransit.Azure.Storage.MessageData;
    using MassTransit.Definition;
    using MassTransit.MessageData;
    using Microsoft.Azure.ServiceBus.Primitives;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Identity.Client;
    using System;
    using System.Reflection;
    using Xunit;

    public class AmFixture : IDisposable
    {
        public TestAmDbContext MemoryDbContext { get; private set; }
        public IConfiguration Configuration { get; private set; }
        public IBus Bus { get; private set; }
        public AmDbContext DbContext { get; private set; }
        public IMapper Mapper { get; private set; }

        public AmFixture()
        {
            this.ConfigureAutoMapper();

            var m = new MappingProfile(Assembly.GetExecutingAssembly());

            this.Configuration = ConfigurationHelper.FromJson();

            var section = this.Configuration.GetSection(EasyConfiguration.Key);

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
                    messageDataRepository = new RedisMessageDataRepository(ContainerContext.Current.Configuration.Global.Cache.Connection.Url, ContainerContext.Current.Configuration.Global.Cache.CleanUp);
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

            this.Bus = bus;

            this.DbContext = new AmDbContext(this.Configuration);

            /*
             this.DbContext = new TestAmDbContext();

            var roles = new List<Role>
            {
                new Role
                {
                    Id = Guid.Parse("cc96ad0a-b477-4f38-9a59-03003cf252ae"),
                    Name = "TestRole",
                    Description = "This is the main role for am tests",
                    Label = "Used for am testing",
                    RoleRights = 1000,
                },
                new Role
                {
                    Id = Guid.NewGuid(),
                    Name = Roles.E3User,
                    Description = "E3 user",
                    Label = "E3 user",
                    RoleRights = 1000,
                }
            };

            var users = new List<User>
            {
                new User
                {
                    Id = Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"),
                    Username = "John Doe",
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 1 },
                    Memberships = new List<Membership> { new Membership { Role = new Role() { Id = Guid.NewGuid(), Name = "Admin" } } },
                    Void = "99999999",
                    StatusId = 1000,
                    PositionId = 1000,
                },
                new User
                {
                    Id = Guid.Parse("d37f4455-305d-4fe1-a609-7426b6c60855"),
                    Username = "John Doee",
                    StatusId = (int)EUserStatus.active,
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 2 },
                    IsSuperuser = true,
                    Type = EUserType.admin,
                    Memberships = new List<Membership> { new Membership { Role = roles.First(r => r.Name == Roles.E3User ) } },
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "Inactive John Doe",
                    StatusId = (int)EUserStatus.inactive,
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 3 },
                    Memberships = new List<Membership> { new Membership { Role = new Role() { Id = Guid.NewGuid(), Name = "Admin" } } },
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "Blocked Pass John Doe",
                    StatusId = (int)EUserStatus.blockedPw,
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 4 },
                    Memberships = new List<Membership> { new Membership { Role = new Role() { Id = Guid.NewGuid(), Name = "Admin" } } },
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "Blocked Fraud John Doe",
                    StatusId = (int)EUserStatus.blockedFraud,
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 5 },
                    Memberships = new List<Membership> { new Membership { Role = new Role() { Id = Guid.NewGuid(), Name = "Admin" } } },
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "Delete John Doe",
                    StatusId = (int)EUserStatus.blockedFraud,
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 6 },
                    Memberships = new List<Membership> { new Membership { Role = roles.First() } },
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "00000000-009",
                    Void = "00000000",
                    StatusId = (int)EUserStatus.active,
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 7 },
                    Memberships = new List<Membership> { new Membership { Role = roles.First() } },
                },
                new User { Id = Guid.NewGuid(), Username = "Jane", StatusId = 1000, PositionId = 1000, TypeId = 5 },
                new User {Id = Guid.NewGuid(), Username = "Doe John", Password = "fakeHash", StatusId = (int)EUserStatus.active, PositionId = 1000 },
            };

            var accounts = new List<Account>
            {
                new Account { Id = "11110142", Name = "John Doee", ControllerId = "33333333"},
                new Account { Id = "99999999", Name = "John Doe", ControllerId = "11111111"}
            };

            var memberships = new List<Membership>
            {
                new Membership
                {
                    UserId = Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"),
                    RoleId = Guid.Parse("cc96ad0a-b477-4f38-9a59-03003cf252ae"),
                }
            };

            var userStatusTypes = new List<UserStatusType>
            {
                new UserStatusType
                {
                    Id = 1000,
                    Name = "Type 1",
                }
            };

            var userPositionTypes = new List<UserPositionType>
            {
                new UserPositionType
                {
                    Id = 1000,
                    Name = "Type 1",
                }
            };

            this.DbContext.User.AddRange(users);
            this.DbContext.Account.AddRange(accounts);
            this.DbContext.Role.AddRange(roles);
            this.DbContext.Membership.AddRange(memberships);
            this.DbContext.UserStatusType.AddRange(userStatusTypes);
            this.DbContext.UserPositionType.AddRange(userPositionTypes);
            this.DbContext.SaveChanges();
             */
        }

        public void Dispose()
        {
            if (this.MemoryDbContext != null)
            {
                this.MemoryDbContext.Dispose();
            }

            if (this.DbContext != null)
            {
                this.DbContext.Dispose();
            }
        }

        private void ConfigureAutoMapper()
        {
            this.Mapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<AutoMapperProfile>(); // Use your actual mapping profile class
            }).CreateMapper();

            MappingProfile.MapperInstance = this.Mapper;
        }

        private IBusControl ConfigureBus(IServiceCollection services, IBusRegistrationContext context)
        {
            IBusControl bus = null;
            if (ContainerContext.Current.Configuration.Global.Bus.BrokerType == EBrokerType.Rabbit)
            {
                bus = MassTransit.Bus.Factory.CreateUsingRabbitMq(rmq =>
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
                bus = MassTransit.Bus.Factory.CreateUsingAzureServiceBus(asb =>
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

    }

    [CollectionDefinition("Database collection")]
    public class DatabaseCollection : ICollectionFixture<AmFixture>
    {
        // This class has no code, and is never created. Its purpose is simply
        // to be the place to apply [CollectionDefinition] and all the
        // ICollectionFixture<> interfaces.
    }
}
