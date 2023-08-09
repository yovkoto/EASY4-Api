namespace Light.Easy.Tests.Am
{
    using Moq;
    using Xunit;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.DataAccess;
    using Light.Easy.Web.AM.BusinessLogic;
    using Light.Easy.Web.Am.Domain;
    using System.Threading.Tasks;
    using Light.Easy.Web.Am.Abstractions;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System;
    using Light.Easy.Web.Am.DataAccess;
    using Microsoft.Extensions.Configuration;

    public class UserServiceTests
    {
        [Fact]
        public async void GetUserByKey_UserExists_ReturnsUserName()
        {
            // Arrange
            var mockUsers = new List<User>
            {
                new User { Id = Guid.Empty, Username = "John Doe" },
                new User { Id = Guid.NewGuid(), Username = "Jane" }
            };

            var mockDbSet = GetQueryableMockDbSet(mockUsers);

            //var config = new Mock<IConfiguration>();
            var mockContext = new Mock<AmDbContext>();
            mockContext.Setup(c => c.Set<User>()).Returns(mockDbSet);

            var accountRepository = new AccountRepository(mockContext.Object, null);
            var userRepository = new UserRepository(mockContext.Object, accountRepository, null);


            //// Arrange
            var mockUserRepo = new Mock<IUserRepository>();
            //mockUserRepo.Setup(repo => repo.GetByKey(It.IsAny<int>())).Returns(Task.FromResult(new User { Id = System.Guid.Empty, Username = "John Doe" }));

            var mockAccountService = new Mock<IAccountService>();
            var mockSessionService = new Mock<ISessionService>();
            var mockRoleRepository = new Mock<IRoleRepository>();
            var mockMembershipRepositoryRepository = new Mock<IMembershipRepository>();
            var mockBus = new Mock<IBus>();
            var mockLogger = new Mock<ILogger<UserService>>();
            var userService = new UserService(userRepository, mockAccountService.Object, mockSessionService.Object, mockRoleRepository.Object, mockMembershipRepositoryRepository.Object, mockBus.Object, mockLogger.Object);

            // Act
            var user = await userService.GetByKey(Guid.Empty);

            // Assert
            Assert.Equal("John Doe", user.Username);
        }

        public DbSet<T> GetQueryableMockDbSet<T>(List<T> sourceList) where T : class
        {
            var queryable = sourceList.AsQueryable();

            var dbSet = new Mock<DbSet<T>>();
            dbSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(queryable.Provider);
            dbSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());

            dbSet.Setup(d => d.Add(It.IsAny<T>())).Callback<T>(sourceList.Add);

            return dbSet.Object;
        }

    }
}
