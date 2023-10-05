namespace Light.Easy.Tests.Epm
{
    using Microsoft.Extensions.Configuration;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.EPM.BusinessLogic;
    using Light.Easy.Web.EPM.DataAccess;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Xunit;
    using Xunit.Abstractions;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;

    [Collection("Database collection")]
    public class OptionServiceTest
    {
        private readonly OptionService optionService;
        private readonly IConfiguration configuration;
        private readonly ITestOutputHelper outputHelper;
        private readonly EpmDbContext epmDbContext;

        public OptionServiceTest(ITestOutputHelper _outputHelper)
        {
            this.outputHelper = _outputHelper;

            this.configuration = ConfigurationHelper.FromJson();

            this.epmDbContext = new EpmDbContext(this.configuration);

            var optionRepoMock = new OptionRepository(this.epmDbContext, null);

            this.optionService = new OptionService(optionRepoMock);
        }

        [Fact]
        public async Task GetAllOptions()
        {
            // Act 
            var options = await this.optionService.All();

            // Assert
            Assert.NotNull(options);
        }
    }
}
