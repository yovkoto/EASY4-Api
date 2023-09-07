namespace Light.Easy.Tests.Epm
{
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.EPM.BusinessLogic;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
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

        public ProductServiceTest(ITestOutputHelper output)
        {
            this.output = output;

            this.configuration = ConfigurationHelper.FromJson();

            this.epmContext = new EpmDbContext(this.configuration);

            var productRepoMock = new ProductRepository(this.epmContext, null);

            this.productService = new ProductService(this.epmContext, productRepoMock, ConfigurationHelper.FromJson());
        }

        [Fact]
        public async Task GetCmExport()
        {
            var cm = await this.productService.GetCmExport();

            Assert.NotNull(cm);
            Assert.NotNull(cm.Cable);
            Assert.NotNull(cm.Otelo);

            this.output.WriteLine($"loaded cable: {cm.Cable.Count}");
            this.output.WriteLine($"loaded otelo: {cm.Otelo.Count}");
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
    }
}
