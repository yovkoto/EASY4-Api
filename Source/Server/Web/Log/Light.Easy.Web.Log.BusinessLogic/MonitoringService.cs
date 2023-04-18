namespace Light.Easy.Web.Log.BusinessLogic
{
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Models;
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
    }
}
