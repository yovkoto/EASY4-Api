namespace Light.Easy.Tests.Epm
{
    using Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.EPM.BusinessLogic;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Threading.Tasks;
    using Xunit;
    using Xunit.Abstractions;

    [Collection("Database collection")]
    public class ProductServiceTest
    {
        private readonly ProductService productService;
        private readonly IConfiguration configuration;
        private readonly ITestOutputHelper output;
        private readonly EpmDbContext epmContext;
        private readonly IMongoService mongoService;

        public ProductServiceTest(ITestOutputHelper output)
        {
            this.output = output;
            this.configuration = ConfigurationHelper.FromJson();
            this.epmContext = new EpmDbContext(this.configuration);
            this.mongoService = new MongoService(MongoDbSettings.ConnectionString);

            var productRepoMock = new ProductRepository(this.epmContext, null);

            this.productService = new ProductService(this.epmContext, productRepoMock, ConfigurationHelper.FromJson(), mongoService);
        }

        [Fact]
        public async Task GetByKey()
        {
            var item = await this.productService.GetByKey("kip-100");

            Assert.NotNull(item);

            this.output.WriteLine($"loaded: {item.Name}");
        }

        [Fact]
        public async Task GetById()
        {
            var item = await this.productService.GetById(100);

            Assert.NotNull(item);

            this.output.WriteLine($"loaded: {item.Name}");
        }

        [Fact]
        public async Task GetProductFamiliesNames()
        {
            var names = await this.productService.GetProductFamiliesNames();

            Assert.NotNull(names);
        }

        [Fact]
        public async Task RemoveByKey_ShouldThrowNullException_WhenNoKeyProvided()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => this.productService.RemoveByKey(null));
        }

        /*        [Fact]
                public async Task GetCmExport_ReturnsCorrectAggregatedData()
                {
                    var result = await productService.GetCmExport();

                    Assert.NotNull(result);
                    Assert.NotEmpty(result.Otelo);
                    Assert.All(result.Otelo, item => Assert.NotNull(item.ProductKey));
                }*/
    }
}
