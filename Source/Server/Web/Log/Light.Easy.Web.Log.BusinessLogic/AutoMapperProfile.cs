namespace Light.Easy.Web.Log.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Domain.Shared.Messaging;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Models;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<JournalBusRequest, LogJournal>();

            this.CreateMap<LogJournal, JournalBusRequest>();

            this.CreateMap<MonitoringModel, MonitoringEntity>();

            this.CreateMap<MonitoringEntity, MonitoringModel>();
        }
    }
}
