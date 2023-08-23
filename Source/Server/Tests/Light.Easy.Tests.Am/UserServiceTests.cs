namespace Light.Easy.Tests.Am
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.BusinessLogic;
    using Light.Easy.Web.AM.DataAccess;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Moq;
    using System;
    using System.Security.Claims;
    using Xunit;

    [Collection("Database collection")]
    public class UserServiceTests
    {
        private readonly UserService userService;
        private DatabaseFixture fixture;

        public UserServiceTests(DatabaseFixture fixture)
        {
            this.fixture = fixture;

            // Arrange
            var accountingRepoMock = new Mock<IAccountRepository>();
            var userRepo = new UserRepository(this.fixture.DbContext, accountingRepoMock.Object, null);

            var accountingServiceMock = new Mock<IAccountService>();
            var sessionServiceMock = new Mock<ISessionService>();
            var roleRepoMock = new Mock<IRoleRepository>();
            var membershipRepoMock = new Mock<IMembershipRepository>();
            var busMock = new Mock<IBus>();
            var loggerMock = new Mock<ILogger<UserService>>();

            this.userService = new UserService(userRepo, accountingServiceMock.Object, sessionServiceMock.Object, roleRepoMock.Object, membershipRepoMock.Object, busMock.Object, loggerMock.Object);

        }

        [Fact]
        public async void GetUserByKey_NullKey_ThrowsException()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.GetByKey(null));
        }

        [Fact]
        public async void GetUserByKey_UserExists_ReturnsUserName()
        {
            // Act
            var user = await this.userService.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            // Assert
            Assert.NotNull(user);
            Assert.Equal("John Doe", user.Username);
        }

        [Fact]
        public async void GetUserByKey_UserNotExists_ThrowsException()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.GetByKey(Guid.Empty));
        }

        [Fact]
        public async void GetUserByUsername_UserExists_ReturnsNotNull()
        {
            // Act
            var user = await this.userService.GetByUsername("John Doe");

            // Assert
            Assert.NotNull(user);
        }

        [Fact]
        public async void GetByUsername_UserNotExists_ThrowsException()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.GetByUsername("nonexisting"));
        }

        [Fact]
        public async void GetByUsername_UserNotExistsNullUsername_ThrowsException()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.GetByUsername(null));
        }

        [Fact]
        public async void GetById_UserExists_ReturnsNotNull()
        {
            // Act
            var user = await this.userService.GetById(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            // Assert
            Assert.NotNull(user);
        }

        [Fact]
        public async void GetById_UserNotExists_ThrowsException()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.GetById(Guid.Empty));
        }

        [Fact]
        public void IsAllowedToAddAccounts_ReturnsFalse()
        {
            var p = EasyPrincipal.ForDemo();
            Assert.False(this.userService.IsAllowedToAddAccounts(p));
        }

        [Fact]
        public void IsAllowedToAddAccounts_ReturnsTrue()
        {
            var p = EasyPrincipal.GetSystem();
            bool isAdmin = p.IsInRole(Roles.PortalAdministrator);
            Assert.True(this.userService.IsAllowedToAddAccounts(p));
        }
    }
}
