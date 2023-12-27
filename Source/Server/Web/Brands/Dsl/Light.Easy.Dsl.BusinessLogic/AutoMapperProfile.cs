namespace Light.Easy.Dsl.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using AutoMapper;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Data.DTO.Vodafone;
    using Light.Easy.Domain.Shared.Models;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<Light.Easy.Domain.Shared.Models.CustomerLogin, Light.Easy.Dsl.Domain.Xml.CustomerLogin>();

            this.CreateMap<Light.Easy.Domain.Shared.Models.Address, Light.Easy.Essentials.Epos.Domain.Dsl.AvailabilityAddress>();
        }
    }
}
