namespace Light.Easy.Tests.Am
{
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.BusinessLogic;
    using Light.Easy.Web.AM.DataAccess;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Moq;
    using System;
    using Xunit;

    [Collection("Database collection")]
    public class UserServiceTests
    {
        private DatabaseFixture fixture;

        public UserServiceTests(DatabaseFixture fixture)
        {
            this.fixture = fixture;
        }

        [Fact]
        public async void GetUserByKey_UserExists_ReturnsUserName()
        {
            // Arrange
            var accountingRepoMock = new Mock<IAccountRepository>();
            var userRepo = new UserRepository(this.fixture.DbContext, accountingRepoMock.Object, null);

            var accountingServiceMock = new Mock<IAccountService>();
            var sessionServiceMock = new Mock<ISessionService>();
            var roleRepoMock = new Mock<IRoleRepository>();
            var membershipRepoMock = new Mock<IMembershipRepository>();
            var busMock = new Mock<IBus>();
            var loggerMock = new Mock<ILogger<UserService>>();

            var userService = new UserService(userRepo, accountingServiceMock.Object, sessionServiceMock.Object, roleRepoMock.Object, membershipRepoMock.Object, busMock.Object, loggerMock.Object);

            // Act
            var user = await userService.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            // Assert
            Assert.NotNull(user);
            Assert.Equal("John Doe", user.Username);
        }
    }
}
