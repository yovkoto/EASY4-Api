namespace Light.Easy.DigitalSigner.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.DigitalSigner.Domain.Messages;
    using MassTransit;
    using Newtonsoft.Json;
    using System;
    using System.Threading.Tasks;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
        }
    }
}
