namespace Light.Easy.Web.Log.BusinessLogic.Profiles
{
    using AutoMapper;
    using Light.Easy.Domain.Shared.Messaging;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Messages;

    public class LogProfile : Profile
    {
        public LogProfile()
        {
            this.CreateMap<JournalBusRequest, LogJournal>().ReverseMap();
            this.CreateMap<Domain.Messages.ForwardedBusMessage, BusMessageEntity>()
                .ForMember(src => src.Message, dst => dst.MapFrom(d => d.ForwardedMessage))
                .ForMember(src => src.QueueType, dst => dst.MapFrom(d => d.QueueType == "deadLetter" ? EBusQueueType.Dead : EBusQueueType.Normal))
                .ReverseMap();

            this.CreateMap<ISendMessageLog, SendMessageLogEntity>().ForMember(dst => dst.Id, src => src.Ignore());
        }
    }
}
