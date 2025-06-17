namespace Light.Easy.Tests.Epm
{
    using Cache.Redis;
    using Domain.Abstractions;
    using EPM.BusinessLogic;
    using EPM.DataAccess.Abstractions;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.Extensions.Configuration;
    using Moq;
    using StackExchange.Redis.Extensions.Core.Abstractions;
    using System.Linq;
    using System.Threading.Tasks;
    using Xunit;
    using Xunit.Abstractions;

    [Collection("Database collection")]
    public class BrandServiceTest
    {
        private readonly BrandService brandService;
        private readonly EpmDbContext epmContext;
        private readonly IConfiguration configuration;
        private readonly ITestOutputHelper output;
        private readonly IBrandRepository mainRepository;
        private readonly ICache cache;

        public BrandServiceTest(ITestOutputHelper output)
        {
            this.output = output;
            this.configuration = ConfigurationHelper.FromJson();
            this.epmContext = new EpmDbContext(this.configuration);
            this.mainRepository = new BrandRepository(this.epmContext);

            var redisCacheClientMock = new Mock<IRedisClient>();
            var redisDatabaseMock = new Mock<IRedisDatabase>();
            redisCacheClientMock.Setup(client => client.GetDefaultDatabase()).Returns(redisDatabaseMock.Object);
            this.cache = new Cache(redisCacheClientMock.Object);
            this.mainRepository = new BrandRepository(this.epmContext);
            this.brandService = new BrandService(mainRepository, this.epmContext, this.cache);
        }

        [Theory]
        [InlineData("vf")]
        [InlineData("vfb")]
        [InlineData("otelo")]
        [InlineData("cable")]
        [InlineData("fibre")]
        [InlineData("dsl")]
        [InlineData("unity")]
        [InlineData("support")]
        [InlineData("scim")]
        [InlineData("srg")]
        public async Task GetByKey_ReturnsCorrectBrandForKey(string key)
        {
            var brand = await brandService.GetByKey(key);

            Assert.NotNull(brand);
            Assert.Equal(key, brand.Key);
        }

        /*[Fact]
        public async Task Export_ReturnsCorrectlyFormattedBrandsList()
        {
            *//*this.cache is null*//*
            var result = await brandService.Export();

            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }*/

        [Fact]
        public Task GetAllBrands_ReturnsAllBrandsWithNestedEntities()
        {
            var result = brandService.GetAllBrands();
            var resultList = result.ToList();

            Assert.NotNull(resultList);
            Assert.NotEmpty(resultList);
            return Task.CompletedTask;
        }
    }
}
