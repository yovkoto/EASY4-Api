namespace Light.Easy.Web.Log.BusinessLogic
{
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Filter;
    using Light.Easy.Web.Log.Domain.Models;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class MonitoringService : IMonitoringService
    {
        private readonly IMonitoringRepository monitoringRepository;

        public MonitoringService(IMonitoringRepository monitoringRepository)
        {
            this.monitoringRepository = monitoringRepository;
        }

        public async Task Log(MonitoringModel model)
        {
            var entity = MappingProfile.MapperInstance.Map<MonitoringEntity>(model);
            await this.monitoringRepository.Add(entity);
        }

        public async Task<MonitoringLogsFilterResponse> GetLogs(MonitoringLogsFilterCriteria model)
        {
            var entities = this.monitoringRepository
                .Query()
                .AsNoTracking()
                .Where(x => x.Container.Contains(model.Needle ?? string.Empty) || x.Text.Contains(model.Needle ?? string.Empty) ||
                            x.Username.Contains(model.Needle ?? string.Empty) || x.Code.Contains(model.Needle ?? string.Empty));

            var allCount = entities.Count();

            MonitoringLogsFilterResponse res = new MonitoringLogsFilterResponse();

            if (model.Paging != null)
            {
                entities = entities.Skip(model.Paging.Start).Take(model.Paging.PageSize);
                res.Paging = model.Paging;
                res.Paging.All = allCount;
            }

            var logs = MappingProfile.MapperInstance.Map<IEnumerable<MonitoringEntity>>(await entities.ToListAsync());
            res.Logs = logs;

            return res;
        }

        public async Task<List<string>> GetContainers()
        => await this.monitoringRepository.GetContainers();

        public async Task<LinqFilterResponse> LinqFilter(MonitoringLogsFilterCriteria model)
        => await this.monitoringRepository.LinqFilter(model);
    }
}
