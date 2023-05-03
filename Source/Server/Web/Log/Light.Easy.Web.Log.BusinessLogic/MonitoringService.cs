namespace Light.Easy.Web.Log.BusinessLogic
{
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Filter;
    using Light.Easy.Web.Log.Domain.Models;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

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
                .Where(x => x.Container.Contains(model.Needle ?? "") || x.Text.Contains(model.Needle ?? "") ||
                            x.Username.Contains(model.Needle ?? "") || x.Code.Contains(model.Needle ?? ""));

            var allCount = entities.Count();

            MonitoringLogsFilterResponse res = new MonitoringLogsFilterResponse();

            if (model.Paging != null)
            {
                entities = entities.Skip(model.Paging.Start).Take(model.Paging.PageSize);
                res.Paging = model.Paging;
                res.Paging.All = allCount;
            }

            var logs = MappingProfile.MapperInstance.Map<IEnumerable<MonitoringModel>>(await entities.ToListAsync());
            res.Logs = logs;

            return res;
        }
    }
}
