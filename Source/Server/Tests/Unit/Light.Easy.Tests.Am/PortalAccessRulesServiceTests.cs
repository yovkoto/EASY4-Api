/* kp commented by aymen and nils request 21.11.2023 => we dont have redis / bus / connections to other services also we need to write unit tests
namespace Light.Easy.Tests.Am
{
    using AutoMapper;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.BusinessLogic;
    using Light.Easy.Web.AM.DataAccess;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Xunit;

    [Collection("Database collection")]

    public class PortalAccessRulesServiceTests
    {
        private readonly IPortalAccessRulesService portalService;
        private readonly IRoleRepository roleRepo;
        private IMapper mapper;
        private readonly TestAmDbContext amDbContext;

        public PortalAccessRulesServiceTests()
        {
            this.ConfigureAutoMapper();

            this.amDbContext = new TestAmDbContext();

            var portalRulesRepoMock = new PortalAccessRulesRepository(this.amDbContext);

            this.roleRepo = new RoleRepository(this.amDbContext);

            this.portalService = new PortalAccessRulesService(portalRulesRepoMock, this.amDbContext);
        }

        [Fact]
        public async Task AddRules()
        {
            var rule = new PortalAccessRules { Id = 1 };

            await this.portalService.Add(rule);

            Assert.True(this.amDbContext.PortalAccessRules.Contains(rule));
        }

        [Fact]
        public async Task GetPortalWorkingHours()
        {
            var rule = new PortalAccessRules { Id = 2, HourFrom = DateTime.Now, HourTo = DateTime.Now.AddMinutes(2) };

            await this.portalService.Add(rule);

            var workingHours = await this.portalService.GetWorkingHours();

            Assert.IsType<List<object>>(workingHours);
        }

        [Fact]
        public async Task GetPortalWorkingDays()
        {
            var rule = new PortalAccessRules { Id = 3, DateFrom = DateTime.Now.Date, DateTo = DateTime.Now.Date.AddDays(2) };

            await this.portalService.Add(rule);

            var workingDays = await this.portalService.GetWorkingDays();

            Assert.IsType<List<object>>(workingDays);
        }

        [Fact]
        public async Task GetRulesByKey()
        {
            var rule = new PortalAccessRules { Id = 4 };

            await this.portalService.Add(rule);

            var portalRule = await this.portalService.GetByKey(1);

            Assert.IsType<PortalAccessRules>(portalRule);
        }

        [Fact]
        public async Task LinqFilter()
        {
            var rule = new PortalAccessRules { Id = 5 };

            await this.portalService.Add(rule);

            var criteria = new PortalFilterCriteria
            {
                Paging = new Domain.Shared.Models.Pagination
                {
                    Start = 0,
                    PageSize = 10
                }
            };

            var portalCriteria = await this.portalService.LinqFilter(criteria);

            Assert.IsType<LinqFilterResponse>(portalCriteria);
        }

        [Fact]
        public async Task RemoveRules()
        {
            var rule = new PortalAccessRules { Id = 7, DateFrom = DateTime.Now.Date, DateTo = DateTime.Now.Date.AddDays(2) };

            await this.portalService.Add(rule);

            var existingRule = await this.portalService.GetByKey(7);

            this.amDbContext.Entry(existingRule).State = EntityState.Detached;

            var ruleDTO = MappingProfile.MapperInstance.Map<PortalAccessRulesDTO>(existingRule);

            await this.portalService.Remove(ruleDTO);

            Assert.False(this.amDbContext.PortalAccessRules.Contains(existingRule));
        }

        [Fact]
        public async Task GetRoleNames()
        {
            var role1 = new Role { Id = Guid.NewGuid(), Name  = "Test1" };
            var role2 = new Role { Id = Guid.NewGuid(), Name = "Test2" };

            await this.roleRepo.Add(role1);
            await this.roleRepo.Add(role2);

            var roleNames = await this.portalService.GetRoleNames();

            Assert.IsAssignableFrom<IEnumerable<object>>(roleNames);
        }

        private void ConfigureAutoMapper()
        {
            this.mapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<AutoMapperProfile>();
            }).CreateMapper();

            MappingProfile.MapperInstance = this.mapper;
        }
    }
}
*/