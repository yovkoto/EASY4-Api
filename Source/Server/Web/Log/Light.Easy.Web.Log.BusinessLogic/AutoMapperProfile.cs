namespace Light.Easy.Web.Log.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Domain.Shared.Messaging;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Filter;
    using Light.Easy.Web.Log.Domain.Models;
    using System;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<SentEmailNotificationEntity, EmailNotificationModel>()
                .ReverseMap();

            this.CreateMap<JournalBusRequest, LogJournal>();

            this.CreateMap<LogJournal, JournalBusRequest>();

            this.CreateMap<MonitoringModel, MonitoringEntity>();

            this.CreateMap<MonitoringEntity, MonitoringModel>();

            this.CreateMap<LogJournal, LinqJournalFilterModel>()
               .ForMember(t => t.Id, s => s.MapFrom(d => d.Id))
               .ForMember(t => t.Text, s => s.MapFrom(d => d.Text))
               .ForMember(t => t.Code, s => s.MapFrom(d => d.Code))
               .ForMember(t => t.Type, s => s.MapFrom(d => d.Type))
               .ForMember(t => t.Container, s => s.MapFrom(d => d.Container))
               .ForMember(t => t.Status, s => s.MapFrom(d => d.Status))
               .ForMember(t => t.OperationId, s => s.MapFrom(d => d.OperationId));

            this.CreateMap<MonitoringEntity, LinqMonitoringLogsFilterModel>()
               .ForMember(t => t.Id, s => s.MapFrom(d => d.Id))
               .ForMember(t => t.Text, s => s.MapFrom(d => d.Text))
               .ForMember(t => t.Code, s => s.MapFrom(d => d.Code))
               .ForMember(t => t.Status, s => s.MapFrom(d => Enum.GetName(typeof(EMonitoringStatus), d.Status)))
               .ForMember(t => t.Type, s => s.MapFrom(d => d.Type.ToString()))
               .ForMember(t => t.Container, s => s.MapFrom(d => d.Container));
        }
    }
}
