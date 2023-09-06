namespace Light.Easy.Tests.Epm
{
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.EPM.BusinessLogic;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.Extensions.Configuration;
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

            this.output.WriteLine($"Configuration: {!(configuration == null)}");

            var productRepoMock = new ProductRepository(this.epmContext, null);

            this.productService = new ProductService(this.epmContext, productRepoMock, ConfigurationHelper.FromJson());
        }

        [Fact]
        public async Task GetCmExport()
        {
            var cm = await this.productService.GetCmExport();

            await Assert.ThrowsAsync<EasyException>(() => this.productService.GetCmExport());
        }

        [Fact]
        public async Task GetByKey()
        {
            var item = await this.productService.GetByKey(new List<string>() { "5" });

            Assert.NotNull(item);
        }
    }
}
