namespace Light.Easy.Web.Log.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Messaging;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Log.Domain;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<JournalBusRequest, LogJournal>();

            this.CreateMap<LogJournal, JournalBusRequest>();
        }
    }
}
