namespace Light.Easy.Tests.Am
{
    using Moq;
    using Xunit;
    using Light.Easy.Web.AM.DataAccess;
    using Light.Easy.Web.Am.Abstractions;
    using System;

    [Collection("Database collection")]
    public class UserRepositoryTests
    {
        private DatabaseFixture fixture;

        public UserRepositoryTests(DatabaseFixture fixture)
        {
            this.fixture = fixture;
        }

        [Fact]
        public async void GetUserByKey_UserExists_ReturnsUserName()
        {
            // Arrange
            var accountingRepo = new Mock<IAccountRepository>();
            var userRepo = new UserRepository(this.fixture.DbContext, accountingRepo.Object, null);

            // Act
            var user = await userRepo.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            // Assert
            Assert.NotNull(user);
            Assert.Equal("John Doe", user.Username);
        }

    }
}
