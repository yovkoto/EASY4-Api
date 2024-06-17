/* kp commented by aymen and nils request 21.11.2023 => we dont have redis / bus / connections to other services also we need to write unit tests
 namespace Light.Easy.Tests.Epm
{
    using Light.Easy.Connectivity.Domain.ContractManager;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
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
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Microsoft.Identity.Client;
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Reflection;
    using System.Threading.Tasks;
    using Xunit;
    using Xunit.Abstractions;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Domain.Data;
    public class GetBrandTest
    {
        private readonly DatabaseFixture _databaseFixture;
        private readonly ITestOutputHelper output;
        private readonly EpmDbContext epmDbContext;
        private readonly ILogger logger;
        private readonly IConfiguration configuration;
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

            var pr = services.BuildServiceProvider(true);
            var bus = (IBus)pr.GetService(typeof(IBus));

            this.epmDbContext = new EpmDbContext(configuration);
            this.brandRepository = new BrandRepository(epmDbContext);
            this.brandService = new BrandService(brandRepository, epmDbContext, cache);
        }

        [Theory]
        [InlineData(BrandKeys.Vodafone)]
        [InlineData(BrandKeys.Dsl)]
        [InlineData(BrandKeys.Cable2)]
        [InlineData(BrandKeys.Otelo)]
        [InlineData(BrandKeys.Tivano)]
        public async Task GetBrandByEndpoint(string brand)
        {
            HttpClient httpClient = new HttpClient();
            string apiUrl = $"https://easy4-ms.tradelight.net/epm/brand/{brand}";

            Task timeoutTask = Task.Delay(TimeSpan.FromSeconds(5));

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
        [InlineData(BrandKeys.Cable2)]
        [InlineData(BrandKeys.Otelo)]
        [InlineData(BrandKeys.Tivano)]
        public async Task GetBrandByService(params object[] keyValues)
        {
            Brand brand = await this.brandService.GetByKey(keyValues);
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

 */