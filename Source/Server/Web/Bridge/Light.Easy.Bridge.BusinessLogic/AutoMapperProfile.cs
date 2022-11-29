namespace Light.Easy.Bridge.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Web.Log.Domain;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<Sms, SendMessageLogEntity>()
            .ForMember(t => t.MessageType, s => s.MapFrom(d => d.Type))
                .ForMember(t => t.Reciever, s => s.MapFrom(d => d.Mobile));

            this.CreateMap<SendMessageLogEntity, Sms>()
             .ForMember(t => t.Type, s => s.MapFrom(d => d.MessageType))
                .ForMember(t => t.Mobile, s => s.MapFrom(d => d.Reciever));

            this.CreateMap<Email, SendMessageLogEntity>()
            .ForMember(t => t.MessageType, s => s.MapFrom(d => d.Type))
                .ForMember(t => t.Reciever, s => s.MapFrom(d => d.Recipient));

        }
    }
}
