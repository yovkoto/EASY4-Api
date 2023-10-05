namespace Light.Easy.Tests.Am
{
    using AutoMapper;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Enums;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Xunit;

    public class DatabaseFixture : IDisposable
    {
        public DatabaseFixture()
        {
            this.ConfigureAutoMapper();

            this.DbContext = new TestAmDbContext();

            var roles = new List<Role>
            {
                new Role
                {
                    Id = Guid.Parse("cc96ad0a-b477-4f38-9a59-03003cf252ae"),
                    Name = "TestRole",
                    Description = "This is the main role for am tests",
                    Label = "Used for am testing",
                    RoleRights = 1000,
                },
                new Role
                {
                    Id = Guid.NewGuid(),
                    Name = Roles.E3User,
                    Description = "E3 user",
                    Label = "E3 user",
                    RoleRights = 1000,
                }
            };

            var users = new List<User>
            {
                new User
                {
                    Id = Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"),
                    Username = "John Doe",
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 1 },
                    Memberships = new List<Membership> { new Membership { Role = new Role() { Id = Guid.NewGuid(), Name = "Admin" } } },
                    Void = "99999999",
                    StatusId = 1000,
                    PositionId = 1000,
                },
                new User
                {
                    Id = Guid.Parse("d37f4455-305d-4fe1-a609-7426b6c60855"),
                    Username = "John Doee",
                    StatusId = (int)EUserStatus.active,
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 2 },
                    IsSuperuser = true,
                    Type = EUserType.admin,
                    Memberships = new List<Membership> { new Membership { Role = roles.First(r => r.Name == Roles.E3User ) } },
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "Inactive John Doe",
                    StatusId = (int)EUserStatus.inactive,
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 3 },
                    Memberships = new List<Membership> { new Membership { Role = new Role() { Id = Guid.NewGuid(), Name = "Admin" } } },
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "Blocked Pass John Doe",
                    StatusId = (int)EUserStatus.blockedPw,
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 4 },
                    Memberships = new List<Membership> { new Membership { Role = new Role() { Id = Guid.NewGuid(), Name = "Admin" } } },
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "Blocked Fraud John Doe",
                    StatusId = (int)EUserStatus.blockedFraud,
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 5 },
                    Memberships = new List<Membership> { new Membership { Role = new Role() { Id = Guid.NewGuid(), Name = "Admin" } } },
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "Delete John Doe",
                    StatusId = (int)EUserStatus.blockedFraud,
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 6 },
                    Memberships = new List<Membership> { new Membership { Role = roles.First() } },
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "00000000-009",
                    Void = "00000000",
                    StatusId = (int)EUserStatus.active,
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 7 },
                    Memberships = new List<Membership> { new Membership { Role = roles.First() } },
                },
                new User { Id = Guid.NewGuid(), Username = "Jane", StatusId = 1000, PositionId = 1000, TypeId = 5 },
                new User {Id = Guid.NewGuid(), Username = "Doe John", Password = "fakeHash", StatusId = (int)EUserStatus.active, PositionId = 1000 },
            };

            var accounts = new List<Account>
            {
                new Account { Id = "11110142", Name = "John Doee", ControllerId = "33333333"},
                new Account { Id = "99999999", Name = "John Doe", ControllerId = "11111111"}
            };

            var memberships = new List<Membership>
            {
                new Membership
                {
                    UserId = Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"),
                    RoleId = Guid.Parse("cc96ad0a-b477-4f38-9a59-03003cf252ae"),
                }
            };

            var userStatusTypes = new List<UserStatusType>
            {
                new UserStatusType
                {
                    Id = 1000,
                    Name = "Type 1",
                }
            };

            var userPositionTypes = new List<UserPositionType>
            {
                new UserPositionType
                {
                    Id = 1000,
                    Name = "Type 1",
                }
            };

            this.DbContext.User.AddRange(users);
            this.DbContext.Account.AddRange(accounts);
            this.DbContext.Role.AddRange(roles);
            this.DbContext.Membership.AddRange(memberships);
            this.DbContext.UserStatusType.AddRange(userStatusTypes);
            this.DbContext.UserPositionType.AddRange(userPositionTypes);
            this.DbContext.SaveChanges();
        }

        public void Dispose()
        {
            // ... clean up test data from the database ...
            this.DbContext.Dispose();
        }

        public TestAmDbContext DbContext { get; private set; }

        private IMapper mapper;

        private void ConfigureAutoMapper()
        {
            this.mapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<AutoMapperProfile>(); // Use your actual mapping profile class
            }).CreateMapper();

            MappingProfile.MapperInstance = this.mapper;
        }

    }

    [CollectionDefinition("Database collection")]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
    {
        // This class has no code, and is never created. Its purpose is simply
        // to be the place to apply [CollectionDefinition] and all the
        // ICollectionFixture<> interfaces.
    }
}
