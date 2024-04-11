/* kp commented by aymen and nils request 21.11.2023 => we dont have redis / bus / connections to other services also we need to write unit tests
namespace Light.Easy.Tests.Am
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.DataAccess;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Enums;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.EntityFrameworkCore;
    using MongoDB.Driver.Linq;
    using Moq;
    using System;
    using System.Linq;
    using System.Security.Principal;
    using Xunit;

    [Collection("Database collection")]
    public class UserRepositoryTests
    {
        private AmFixture fixture;
        private Mock<IAccountRepository> accountRepo;
        private readonly UserRepository userRepo;

        public UserRepositoryTests(AmFixture fixture)
        {
            this.fixture = fixture;
            this.accountRepo = new Mock<IAccountRepository>();
            this.userRepo = new UserRepository(fixture.MemoryDbContext, this.accountRepo.Object, null);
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

            Assert.NotEmpty(fixture.MemoryDbContext.UserPasswordHistory);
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

            this.fixture.MemoryDbContext.Add(tmpRule);
            this.fixture.MemoryDbContext.Add(tmpRole);

            await this.fixture.MemoryDbContext.SaveChangesAsync();

            var result = await userRepo.IsPortalAccessRulesFollowed(user);

            Assert.False(result);

            this.fixture.MemoryDbContext.Remove(tmpRule);
            this.fixture.MemoryDbContext.Remove(tmpRole);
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

            this.fixture.MemoryDbContext.Add(tmpRule);
            this.fixture.MemoryDbContext.Add(tmpRole);

            await this.fixture.MemoryDbContext.SaveChangesAsync();

            var result = await userRepo.IsPortalAccessRulesFollowed(user);

            Assert.True(result);

            this.fixture.MemoryDbContext.Remove(tmpRule);
            this.fixture.MemoryDbContext.Remove(tmpRole);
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

            this.fixture.MemoryDbContext.Add(tmpRule);
            this.fixture.MemoryDbContext.Add(tmpRole);
            await this.fixture.MemoryDbContext.SaveChangesAsync();

            var result = await userRepo.IsPortalAccessRulesFollowed(user);

            Assert.True(result);

            this.fixture.MemoryDbContext.Remove(tmpRule);
            this.fixture.MemoryDbContext.Remove(tmpRole);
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

            this.fixture.MemoryDbContext.Add(tmpRule);
            this.fixture.MemoryDbContext.Add(tmpRole);
            await this.fixture.MemoryDbContext.SaveChangesAsync();

            var result = await userRepo.IsPortalAccessRulesFollowed(user);

            Assert.False(result);

            this.fixture.MemoryDbContext.Remove(tmpRule);
            this.fixture.MemoryDbContext.Remove(tmpRole);
        }

        [Fact]
        public async void AddFirstLogin_SavesUser()
        {
            var user = await this.userRepo.AddFirstLogin("fakeUser1", "99999999", "FakeUser", "fake@user.com", "0000000000");

            var dbEntity = await this.fixture.MemoryDbContext.User
                .FirstOrDefaultAsync(u => u.Username == "fakeUser1" &&
                                        u.Void == "99999999" &&
                                        u.Firstname == "FakeUser" &&
                                        u.Email == "fake@user.com" &&
                                        u.Mobile == "0000000000");

            Assert.NotNull(dbEntity);
        }

        [Fact]
        public async void LinqFilter_Returns_Correct_Number_Of_Users()
        {
            var principal = new Mock<IPrincipal>();
            principal.Setup(p => p.Identity.Name).Returns("John Doe");

            var filter = new UserFilterCriteria
            {
                Paging = new Pagination
                {
                    Start = 1,
                    PageSize = 2,
                },
            };

            var result = await this.userRepo.LinqFilter(principal.Object, filter);

            Assert.True(result.Data.Count == 2);
        }

        [Fact]
        public async void LinqFilter_Sorts_By_Needle()
        {
            var principal = new Mock<IPrincipal>();
            principal.Setup((p) => p.Identity.Name).Returns("John Doe");

            var filter = new UserFilterCriteria
            {
                Needle = "John",
                Paging = new Pagination
                {
                    Start = 1,
                    PageSize = 2,
                },
            };

            var result = await this.userRepo.LinqFilter(principal.Object, filter);

            Assert.True(result.Data.All(u => (u as LinqUserFilterModel).Username.Contains("John")));
        }

        [Fact]
        public async void GetTypes_Returns_Correct_DbSet()
        {
            var result = await this.userRepo.GetTypes<User>();

            Assert.Equal(result.FirstOrDefault()?.Id, this.fixture.MemoryDbContext.User.FirstOrDefault()?.Id);
        }
    }
}
*/