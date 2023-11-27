namespace Light.Easy.Ds.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Ds.Domain.Dtos;
    using Light.Easy.Ds.Domain.Messages;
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
