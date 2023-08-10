namespace Light.Easy.Tests.Am
{
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.BusinessLogic;
    using Light.Easy.Web.AM.DataAccess;
    using MassTransit;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Moq;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Xunit;
    using AutoMapper;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<User, UserDTO>(); // Configure other mappings as needed
        }
    }

    public class TestAmDbContext : AmDbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase(databaseName: "TestAmDatabase");
        }
    }

    public class UserServiceTests
    {
        private IMapper _mapper;

        private void ConfigureAutoMapper()
        {
            _mapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<AutoMapperProfile>(); // Use your actual mapping profile class
            }).CreateMapper();

            MappingProfile.MapperInstance = _mapper;
        }

        [Fact]
        public async void GetUserByKey_UserExists_ReturnsUserName()
        {
            ConfigureAutoMapper(); // Call the method to configure AutoMapper

            // Arrange
            using var dbContext = new TestAmDbContext();
            var users = new List<User>
            {
                new User { Id = Guid.NewGuid(), Username = "John Doee" },
                new User
                {
                    Id = Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"),
                    Username = "John Doe",
                    Position = new UserPositionType() { Name = "Dev", Id = 1 },
                    Memberships = new List<Membership> { new Membership { Role = new Role() { Id = Guid.NewGuid(), Name = "Admin" } } }
                },
                new User { Id = Guid.NewGuid(), Username = "Jane" }
            }.AsQueryable();

            dbContext.User.AddRange(users);
            dbContext.SaveChanges();

            var accountingRepoMock = new Mock<IAccountRepository>();
            var userRepo = new UserRepository(dbContext, accountingRepoMock.Object, null);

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
