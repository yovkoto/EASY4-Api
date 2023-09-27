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
    using Microsoft.EntityFrameworkCore;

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
        public async void IsPortalAccessRulesFollowed_Access_Type_Block_In_Time_Returns_False()
        {
            var user = await userRepo.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            var tmpRule = new PortalAccessRules
            {
                Id = 2001,
                DateFrom = DateTime.Now.Subtract(TimeSpan.FromHours(1)),
                DateTo = DateTime.Now.AddHours(2),
                HourFrom = DateTime.Now.Subtract(TimeSpan.FromHours(1)),
                HourTo = DateTime.Now.AddHours(2),
                DaysOfWeek = EDay.NoneDay,
                Type = AccessTypeEnum.Block,
            };

            var tmpRole = new PortalAccessRoles
            {
                Id = 2001,
                RoleId = Guid.Parse("cc96ad0a-b477-4f38-9a59-03003cf252ae"),
                PortalAccessRuleId = tmpRule.Id,
            };

            this.fixture.DbContext.Add(tmpRule);
            this.fixture.DbContext.Add(tmpRole);

            await this.fixture.DbContext.SaveChangesAsync();

            var result = await userRepo.IsPortalAccessRulesFollowed(user);

            Assert.False(result);

            this.fixture.DbContext.Remove(tmpRule);
            this.fixture.DbContext.Remove(tmpRole);
        }

        [Fact]
        public async void IsPortalAccessRulesFollowed_Access_Type_Block_Not_In_Time_Returns_True()
        {
            var user = await userRepo.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            var tmpRule = new PortalAccessRules
            {
                Id = 2002,
                DateFrom = DateTime.Now.AddHours(1),
                DateTo = DateTime.Now.AddHours(2),
                HourFrom = DateTime.Now.AddHours(1),
                HourTo = DateTime.Now.AddHours(2),
                DaysOfWeek = EDay.NoneDay,
                Type = AccessTypeEnum.Block,
            };

            var tmpRole = new PortalAccessRoles
            {
                Id = 2002,
                RoleId = Guid.Parse("cc96ad0a-b477-4f38-9a59-03003cf252ae"),
                PortalAccessRuleId = tmpRule.Id,
            };

            this.fixture.DbContext.Add(tmpRule);
            this.fixture.DbContext.Add(tmpRole);

            await this.fixture.DbContext.SaveChangesAsync();

            var result = await userRepo.IsPortalAccessRulesFollowed(user);

            Assert.True(result);

            this.fixture.DbContext.Remove(tmpRule);
            this.fixture.DbContext.Remove(tmpRole);
        }

        [Fact]
        public async void IsPortalAccessRulesFollowed_Access_Type_Allow_In_Time_Returns_True()
        {
            var user = await userRepo.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));
            var tmpRule = new PortalAccessRules
            {
                Id = 2003,
                DateFrom = DateTime.Now.Subtract(TimeSpan.FromHours(1)),
                DateTo = DateTime.Now.AddHours(2),
                HourFrom = DateTime.Now.Subtract(TimeSpan.FromHours(1)),
                HourTo = DateTime.Now.AddHours(2),
                DaysOfWeek = EDay.NoneDay,
                Type = AccessTypeEnum.Allow,
            };

            var tmpRole = new PortalAccessRoles
            {
                Id = 2003,
                RoleId = Guid.Parse("cc96ad0a-b477-4f38-9a59-03003cf252ae"),
                PortalAccessRuleId = tmpRule.Id,
            };

            this.fixture.DbContext.Add(tmpRule);
            this.fixture.DbContext.Add(tmpRole);
            await this.fixture.DbContext.SaveChangesAsync();

            var result = await userRepo.IsPortalAccessRulesFollowed(user);

            Assert.True(result);

            this.fixture.DbContext.Remove(tmpRule);
            this.fixture.DbContext.Remove(tmpRole);
        }

        [Fact]
        public async void IsPortalAccessRulesFollowed_Access_Type_Allow_Not_In_Time_Returns_False()
        {
            var user = await userRepo.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            var tmpRule = new PortalAccessRules
            {
                Id = 2004,
                DateFrom = DateTime.Now.AddHours(1),
                DateTo = DateTime.Now.AddHours(2),
                HourFrom = DateTime.Now.AddHours(1),
                HourTo = DateTime.Now.AddHours(2),
                DaysOfWeek = EDay.NoneDay,
                Type = AccessTypeEnum.Allow,
            };

            var tmpRole = new PortalAccessRoles
            {
                Id = 2004,
                RoleId = Guid.Parse("cc96ad0a-b477-4f38-9a59-03003cf252ae"),
                PortalAccessRuleId = tmpRule.Id,
            };

            this.fixture.DbContext.Add(tmpRule);
            this.fixture.DbContext.Add(tmpRole);
            await this.fixture.DbContext.SaveChangesAsync();

            var result = await userRepo.IsPortalAccessRulesFollowed(user);

            Assert.False(result);

            this.fixture.DbContext.Remove(tmpRule);
            this.fixture.DbContext.Remove(tmpRole);
        }

        [Fact]
        public async void AddFirstLogin_SavesUser()
        {
            var user = await this.userRepo.AddFirstLogin("fakeUser1", "99999999", "FakeUser", "fake@user.com", "0000000000");

            var dbEntity = await this.fixture.DbContext.User
                .FirstOrDefaultAsync(u => u.Username == "fakeUser1" &&
                                        u.Void == "99999999" &&
                                        u.Firstname == "FakeUser" &&
                                        u.Email == "fake@user.com" &&
                                        u.Mobile == "0000000000");

            Assert.NotNull(dbEntity);
        }
    }
}
