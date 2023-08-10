namespace Light.Easy.Tests.Am
{
    using Moq;
    using Xunit;
    using Light.Easy.Web.AM.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using System.Threading.Tasks;
    using Light.Easy.Web.Am.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System;
    using Light.Easy.Web.Am.DataAccess;

    public class UserRepositoryTests
    {
        [Fact]
        public async void GetUserByKey_UserExists_ReturnsUserName()
        {
            // Arrange
            var mockUsers = new List<User>
            {
                new User { Id = Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"), Username = "John Doe" },
                new User { Id = Guid.NewGuid(), Username = "Jane" }
            };

            var mockDbSet = new Mock<DbSet<User>>();
            mockDbSet.Setup(d => d.FindAsync(It.IsAny<object[]>()))
             .Returns<object[]>(keyValues =>
             {
                 var key = (Guid)keyValues[0]; // Convert the first object in keyValues to Guid
                 return new ValueTask<User>(mockUsers.FirstOrDefault(u => u.Id == key));
             });

            var mockContext = new Mock<AmDbContext>();
            mockContext.Setup(c => c.Set<User>()).Returns(mockDbSet.Object);

            var accountingRepo = new Mock<IAccountRepository>();
            var userRepo = new UserRepository(mockContext.Object, accountingRepo.Object, null);

            // Act
            var user = await userRepo.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            // Assert
            Assert.NotNull(user);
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
