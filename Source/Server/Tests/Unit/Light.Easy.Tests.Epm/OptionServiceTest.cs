namespace Light.Easy.Tests.Epm
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.EPM.BusinessLogic;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Xunit;
    using Xunit.Abstractions;

    [Collection("Database collection")]
    public class OptionServiceTest
    {
        private readonly OptionService optionService;
        private readonly IConfiguration configuration;
        private readonly ITestOutputHelper outputHelper;
        private readonly TestEpmDbContext epmDbContext;

        public OptionServiceTest(ITestOutputHelper _outputHelper)
        {
            this.outputHelper = _outputHelper;

            this.configuration = ConfigurationHelper.FromJson();

            this.epmDbContext = new TestEpmDbContext(this.configuration);

            var optionRepoMock = new OptionRepository(this.epmDbContext, null);

            this.optionService = new OptionService(optionRepoMock);
        }

        [Fact]
        public async Task AddOption()
        {
            var option = new Option
            {
                OsfKey = "testAddOption",
                BrandId = 1,
                FamilyId = 2,
            };
            await this.optionService.Add(option);

            Assert.NotNull(this.epmDbContext.Option.FirstOrDefault(x => x.OsfKey == option.OsfKey));
        }

        [Fact]
        public async Task RemoveOption()
        {
            var option = new Option
            {
                OsfKey = "testRemoveOption",
                BrandId = 1,
                FamilyId = 2,
            };

            await this.optionService.Add(option);

            var optionInDb = await this.epmDbContext.Option.FirstOrDefaultAsync(x => x.OsfKey == option.OsfKey);

            await this.optionService.Remove(optionInDb);

            var optionRemoved = this.epmDbContext.Option.Any(x => x.OsfKey == option.OsfKey);

            Assert.False(optionRemoved);
        }

        [Fact]
        public async Task AddOptions()
        {
            var optionList = new List<Option>();

            var option1 = new Option
            {
                OsfKey = "testAddOptions1",
                BrandId = 1,
                FamilyId = 2,
            };

            var option2 = new Option
            {
                OsfKey = "testAddOptions2",
                BrandId = 1,
                FamilyId = 2,
            };

            optionList.Add(option1);
            optionList.Add(option2);

            await this.optionService.AddRange(optionList);

            Assert.NotNull(await this.epmDbContext.Option.FirstOrDefaultAsync(x => x.OsfKey == option1.OsfKey));
            Assert.NotNull(await this.epmDbContext.Option.FirstOrDefaultAsync(x => x.OsfKey == option2.OsfKey));
        }
    }
}
