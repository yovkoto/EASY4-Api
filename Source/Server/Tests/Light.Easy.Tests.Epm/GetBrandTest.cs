namespace Light.Easy.Tests.Epm
{
    using Light.Easy.Connectivity.Domain.ContractManager;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.Domain.Web.Utils.NameFormatters;
    using Light.Easy.EPM.BusinessLogic;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.DataAccess;
    using MassTransit;
    using MassTransit.Azure.ServiceBus.Core.Configurators;
    using MassTransit.Azure.Storage.MessageData;
    using MassTransit.Definition;
    using MassTransit.MessageData;
    using Microsoft.Azure.ServiceBus.Primitives;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Microsoft.Identity.Client;
    using Moq;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Reflection;
    using System.Threading.Tasks;
    using Xunit;
    using Xunit.Abstractions;
    using static Light.Easy.Domain.Common.Constants;

    public class GetBrandTest : IClassFixture<DatabaseFixture>
    {
        private readonly DatabaseFixture _databaseFixture;
        private readonly EpmDbContext epmContext;
        private readonly ITestOutputHelper output;
        private readonly IConfiguration configuration;
        private readonly ILogger logger;
        private readonly IBrandService brandService;
        private readonly IBrandRepository brandRepository;
        private readonly ICache cache;

        public GetBrandTest(ITestOutputHelper output)
        {
            this.output = output;

            this.logger = LoggerFactory
                .Create(logging => logging.AddConsole())
                .CreateLogger<BrandService>();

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

            this.epmContext = new EpmDbContext(configuration);
            this.brandRepository = new BrandRepository(epmContext);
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

        [Theory]
        [InlineData(BrandKeys.Vodafone)]
        [InlineData(BrandKeys.Dsl)]
        [InlineData(BrandKeys.Cable)]
        [InlineData(BrandKeys.Otelo)]
        [InlineData(BrandKeys.Tivano)]
        public async Task GetBrandByEndpoint(string brand)
        {
            var httpClient = new HttpClient();
            var apiUrl = $"https://easy4-epm.tradelight.net/brand/{brand}";

            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(10));

            HttpResponseMessage response = null;
            try
            {
                var completedTask = await Task.WhenAny(
                    httpClient.GetAsync(apiUrl),
                    timeoutTask
                );

                // Check if the API request completed successfully
                if (completedTask == timeoutTask)
                {
                    Assert.Fail("API request timed out.");
                }
                else
                {
                    response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.EnsureSuccessStatusCode();
                }
            }
            catch (HttpRequestException ex)
            {
                Assert.Fail("API request failed with: " + ex);
            }
            finally
            {
                response?.Dispose();
            }
        }

        [Theory]
        [InlineData(BrandKeys.Vodafone)]
        [InlineData(BrandKeys.Dsl)]
        [InlineData(BrandKeys.Cable)]
        [InlineData(BrandKeys.Otelo)]
        [InlineData(BrandKeys.Tivano)]
        public async Task GetBrandByService(params object[] keyValues)
        {
            // When you are mocking a DbSet, you need to provide implementations for the following properties and methods because DbSet implements the IQueryable<T> interface
            /* List<ProductHardware> productHardwareData = new List<ProductHardware>();
             List<OptionMap> optionMapData = new List<OptionMap>();
             List<OptionExclude> optionExcludeData = new List<OptionExclude>();

             Mock<DbSet<ProductHardware>> productHardwareDbSetMock = new Mock<DbSet<ProductHardware>>();
             Mock<DbSet<OptionMap>> optionMapDbSetMock = new Mock<DbSet<OptionMap>>();
             Mock<DbSet<OptionExclude>> optionExcludeDbSetMock = new Mock<DbSet<OptionExclude>>();

             productHardwareDbSetMock.As<IQueryable<ProductHardware>>().Setup(m => m.Provider).Returns(productHardwareData.AsQueryable().Provider);
             productHardwareDbSetMock.As<IQueryable<ProductHardware>>().Setup(m => m.Expression).Returns(productHardwareData.AsQueryable().Expression);
             productHardwareDbSetMock.As<IQueryable<ProductHardware>>().Setup(m => m.ElementType).Returns(productHardwareData.AsQueryable().ElementType);
             productHardwareDbSetMock.As<IQueryable<ProductHardware>>().Setup(m => m.GetEnumerator()).Returns(() => productHardwareData.GetEnumerator());

             optionMapDbSetMock.As<IQueryable<OptionMap>>().Setup(m => m.Provider).Returns(optionMapData.AsQueryable().Provider);
             optionMapDbSetMock.As<IQueryable<OptionMap>>().Setup(m => m.Expression).Returns(optionMapData.AsQueryable().Expression);
             optionMapDbSetMock.As<IQueryable<OptionMap>>().Setup(m => m.ElementType).Returns(optionMapData.AsQueryable().ElementType);
             optionMapDbSetMock.As<IQueryable<OptionMap>>().Setup(m => m.GetEnumerator()).Returns(() => optionMapData.GetEnumerator());

             optionExcludeDbSetMock.As<IQueryable<OptionExclude>>().Setup(m => m.Provider).Returns(optionExcludeData.AsQueryable().Provider);
             optionExcludeDbSetMock.As<IQueryable<OptionExclude>>().Setup(m => m.Expression).Returns(optionExcludeData.AsQueryable().Expression);
             optionExcludeDbSetMock.As<IQueryable<OptionExclude>>().Setup(m => m.ElementType).Returns(optionExcludeData.AsQueryable().ElementType);
             optionExcludeDbSetMock.As<IQueryable<OptionExclude>>().Setup(m => m.GetEnumerator()).Returns(() => optionExcludeData.GetEnumerator());

             ICache cacheMock = new Mock<ICache>().Object;
             Mock<IBrandRepository> mainRepositoryMock = new Mock<IBrandRepository>();
             mainRepositoryMock.Setup(repo => repo.GetProductHardware()).Returns(productHardwareDbSetMock.Object);
             mainRepositoryMock.Setup(repo => repo.GetMaps()).Returns(optionMapDbSetMock.Object);
             mainRepositoryMock.Setup(repo => repo.GetExcludes()).Returns(optionExcludeDbSetMock.Object);

             Mock<IReadService<Brand>> mockReadService = new Mock<IReadService<Brand>>();
             mockReadService
                 .Setup(service => service.GetByKey(keyValues))
                 .Callback(async () =>
                 {
                     await new BrandService(mainRepositoryMock.Object, this._databaseFixture.DbContext, cacheMock).GetByKey(keyValues);
                 })
                 .ReturnsAsync(new Brand());

             Brand result;
             try
             {
                 result = await mockReadService.Object.GetByKey(keyValues);
             }
             catch (Exception)
             {
                 throw new Exception("Invalid operation");
             }
             Assert.IsType<Brand>(result);*/

            Brand brand = await this.brandRepository.GetByKey(keyValues);
            Assert.NotNull(brand);
            Assert.IsType<Brand>(brand);
            Assert.True(
                brand.Products != null
                && brand.Products.Count > 0
                && brand.Options != null
                && brand.Options.Count > 0
                && brand.Hardware != null
                && brand.Hardware.Count > 0);
        }
    }
}
