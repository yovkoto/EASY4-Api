namespace Light.Easy.Web.AM.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Domain;
    using System.Linq;
    using Microsoft.EntityFrameworkCore;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.AM.Domain.Filter;

    public class PortalAccessRulesService : IPortalAccessRulesService
    {
        private readonly IPortalAccessRulesRepository mainRepository;
        private readonly AmDbContext dbContext;

        public PortalAccessRulesService(
            IPortalAccessRulesRepository mainRepository,
            AmDbContext amDbContext)
        {
            this.mainRepository = mainRepository;
            this.dbContext = amDbContext;
        }

        public async Task<PortalAccessRules> Add(PortalAccessRules entity)
            => await this.mainRepository.Add(entity);

        public async Task<IEnumerable<object>> GetRoleNames()
        {
            var roleNames = await this.dbContext.Role.Select(r => new
            {
                r.Id,
                r.Name
            }).ToListAsync();
            return roleNames;
        }

        public async Task<List<object>> GetWorkingHours()
        {
            AmDbContext dbContext = this.dbContext as AmDbContext;

            var workingHours = await dbContext.PortalAccessRules
                .Where(rule => rule.HourFrom.HasValue && rule.HourTo.HasValue)
                .Select(rule => new { From = rule.HourFrom.Value.Hour, To = rule.HourTo.Value.Hour })
                .ToListAsync();

            return workingHours.Cast<object>().ToList();
        }

        public async Task<List<object>> GetWorkingDays()
        {
            AmDbContext dbContext = this.dbContext as AmDbContext;

            var workingHours = await dbContext.PortalAccessRules
                .Select(rule => new { From = rule.DateFrom.DayOfWeek, To = rule.DateTo.DayOfWeek })
                .ToListAsync();

            return workingHours.Cast<object>().ToList();
        }

        public async Task<LinqFilterResponse> LinqFilter(PortalFilterCriteria model)
        {
            return await this.mainRepository.LinqFilter(model);
        }

        public async Task Remove(PortalAccessRulesDTO entity)
        {
            var rule = MappingProfile.MapperInstance.Map<PortalAccessRules>(entity);
            await this.mainRepository.Remove(rule);
        }

        public Task<IEnumerable<PortalAccessRules>> AddRange(IEnumerable<PortalAccessRules> entities) => throw new NotImplementedException();

        public void Clear() => throw new NotImplementedException();

        public Task<IEnumerable<PortalAccessRules>> Get() => throw new NotImplementedException();

        public async Task<PortalAccessRules> GetByKey(params object[] keyValues)
        => await this.mainRepository.Query()
                .Where(x => x.Id == (int)keyValues[0])
                .FirstOrDefaultAsync();

        public Task RemoveByKey(params object[] keyValues) => throw new NotImplementedException();

        public Task Update(PortalAccessRules entity) => throw new NotImplementedException();

        public Task Remove(PortalAccessRules entity) => throw new NotImplementedException();
    }
}
