namespace Light.Easy.Bridge.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Web.Log.Domain;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<Smes, SendMessageLogEntity>()
            .ForMember(t => t.MessageType, s => s.MapFrom(d => d.Type))
                .ForMember(t => t.Reciever, s => s.MapFrom(d => d.Mobile));

            this.CreateMap<SendMessageLogEntity, Smes>()
             .ForMember(t => t.Type, s => s.MapFrom(d => d.MessageType))
                .ForMember(t => t.Mobile, s => s.MapFrom(d => d.Reciever));

        }
    }
}
