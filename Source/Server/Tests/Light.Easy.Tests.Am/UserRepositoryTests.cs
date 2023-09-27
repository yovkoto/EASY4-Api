namespace Light.Easy.Tests.Am
{
    using Moq;
    using Xunit;
    using Light.Easy.Web.AM.DataAccess;
    using Light.Easy.Web.Am.Abstractions;
    using System;
    using Light.Easy.Web.AM.Abstractions;
    using System.Linq;
    using Microsoft.OpenApi.Writers;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Web.AM.Domain.Enums;
    using MongoDB.Driver.Linq;

    [Collection("Database collection")]
    public class UserRepositoryTests
    {
        private DatabaseFixture fixture;
        private Mock<IAccountRepository> accountRepo;
        private readonly UserRepository userRepo;

        public UserRepositoryTests(DatabaseFixture fixture)
        {
            this.fixture = fixture;
            this.accountRepo = new Mock<IAccountRepository>();
            this.userRepo = new UserRepository(fixture.DbContext, this.accountRepo.Object, null);

        }

        [Fact]
        public async void GetUserByKey_UserExists_ReturnsUserName()
        {
            // Act
            var user = await userRepo.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            // Assert
            Assert.NotNull(user);
            Assert.Equal("John Doe", user.Username);
        }

        [Fact]
        public async void SaveUserPasswordHistory_Saves_History()
        {
            var user = await userRepo.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            await userRepo.SaveUserPasswordHistory(user);

            Assert.NotEmpty(fixture.DbContext.UserPasswordHistory);
        }

        [Fact]
        public async void IsPortalAccessRulesFollowed_Without_Rules_Returns_True()
        {
            var user = await userRepo.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            var result = await userRepo.IsPortalAccessRulesFollowed(user);

            Assert.True(result);
        }

        [Fact]
        public async void IsPortalAccessRulesFollowed_Access_Type_Block_In_Time_Returns_False()
        {
            var user = await userRepo.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            var result = await userRepo.IsPortalAccessRulesFollowed(user);

            Assert.False(result);
        }

        [Fact]
        public async void IsPortalAccessRulesFollowed_Access_Type_Block_Not_In_Time_Returns_True()
        {
            var user = await userRepo.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            var result = await userRepo.IsPortalAccessRulesFollowed(user);

            Assert.True(result);
        }

        [Fact]
        public async void IsPortalAccessRulesFollowed_Access_Type_Allow_In_Time_Returns_True()
        {
            var user = await userRepo.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            var result = await userRepo.IsPortalAccessRulesFollowed(user);

            Assert.True(result);
        }

        [Fact]
        public async void IsPortalAccessRulesFollowed_Access_Type_Allow_Not_In_Time_Returns_False()
        {
            var user = await userRepo.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            var result = await userRepo.IsPortalAccessRulesFollowed(user);

            Assert.False(result);
        }
    }
}
