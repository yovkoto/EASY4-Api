namespace Light.Easy.Tests.Osf
{
    using Light.Easy.Osf.DataAccess;
    using Xunit;

    public class ContractSummaryRepositoryTests : IClassFixture<DatabaseFixture>
    {
        private DatabaseFixture fixture;

        public ContractSummaryRepositoryTests(DatabaseFixture fixture)
        {
            this.fixture = fixture;
        }

        [Fact]
        public void GetByCsId_ReturnsNotNull()
        {
            // Arrange
            string csId = "968ade44-0180-4ad5-bc1a-c4bc8a07828e";
            var csRepo = new ContractSummaryRepository(this.fixture.DbContext);

            // Act
            var cs = csRepo.GetByCsId(csId);

            // Assert
            Assert.NotNull(cs);
        }
    }
}
