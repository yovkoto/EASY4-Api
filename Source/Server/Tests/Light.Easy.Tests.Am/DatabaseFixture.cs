namespace Light.Easy.Tests.Am
{
    using AutoMapper;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Enums;
    using System;
    using System.Collections.Generic;
    using Xunit;

    public class DatabaseFixture : IDisposable
    {
        public DatabaseFixture()
        {
            this.ConfigureAutoMapper();

            this.DbContext = new TestAmDbContext();

            var users = new List<User>
            {
                new User { Id = Guid.NewGuid(), Username = "John Doee" },
                new User
                {
                    Id = Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"),
                    Username = "John Doe",
                    Salutation = new SalutationType() { Name = "Herr" },
                    Position = new UserPositionType() { Name = "Dev", Id = 1 },
                    Memberships = new List<Membership> { new Membership { Role = new Role() { Id = Guid.NewGuid(), Name = "Admin" } } }
                },
                new User { Id = Guid.NewGuid(), Username = "Jane" }
            };

            var accounts = new List<Account>
            {
                new Account { Id = "11110142", Name = "John Doee", ControllerId = "33333333"},
                new Account { Id = "99999999", Name = "John Doe", ControllerId = "11111111"}
            };

            var roles = new List<Role>
            {
                new Role
                {
                    Id = Guid.Parse("cc96ad0a-b477-4f38-9a59-03003cf252ae"),
                    Name = "TestRole",
                    Description = "This is the main role for am tests",
                    Label = "Used for am testing",
                    RoleRights = 1000,
                }
            };

            var memberships = new List<Membership>
            {
                new Membership
                {
                    UserId = Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"),
                    RoleId = Guid.Parse("cc96ad0a-b477-4f38-9a59-03003cf252ae"),
                },
            };

            var portalAccessRules = new List<PortalAccessRules>()
            {
                new PortalAccessRules
                {
                    Id = 1,
                    DateFrom = DateTime.Now.AddDays(1),
                    DateTo = DateTime.Now.AddHours(2),
                    HourFrom = DateTime.Now.AddDays(1),
                    HourTo = DateTime.Now.AddHours(2),
                    DaysOfWeek = EDay.NoneDay,
                    Type = AccessTypeEnum.Block,
                },
                new PortalAccessRules
                {
                    Id = 2,
                    DateFrom = DateTime.Now.Subtract(TimeSpan.FromHours(1)),
                    DateTo = DateTime.Now.AddHours(2),
                    HourFrom = DateTime.Now.Subtract(TimeSpan.FromHours(1)),
                    HourTo = DateTime.Now.AddHours(2),
                    DaysOfWeek = EDay.NoneDay,
                    Type = AccessTypeEnum.Allow,
                }
            };

            var portalAccessRoles = new List<PortalAccessRoles>()
            {
                new PortalAccessRoles
                {
                    Id = 1,
                    RoleId = Guid.Parse("cc96ad0a-b477-4f38-9a59-03003cf252ae"),
                    PortalAccessRuleId = 1,
                },
                new PortalAccessRoles
                {
                    Id = 2,
                    RoleId = Guid.Parse("cc96ad0a-b477-4f38-9a59-03003cf252ae"),
                    PortalAccessRuleId = 2,
                }
            };

            this.DbContext.User.AddRange(users);
            this.DbContext.Account.AddRange(accounts);
            this.DbContext.Role.AddRange(roles);
            this.DbContext.Membership.AddRange(memberships);
            this.DbContext.PortalAccessRules.AddRange(portalAccessRules);
            this.DbContext.PortalAccessRoles.AddRange(portalAccessRoles);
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
