namespace Light.Easy.Fraud.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using AutoMapper;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Fraud.Domain.Model;
    using Light.Easy.Fraud.Domain.Mongo;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<PasswordMaskValidate, FraudEntity>();

            this.CreateMap<PasswordMaskValidate, CustomerPassword>();

            this.CreateMap<PasswordMaskCreate, CustomerPassword>();

            this.CreateMap<CustomerPassword, PasswordMaskResponse>()
                .ForMember(d => d.MaskChar, x => x.MapFrom(s => CustomerPassword.MaskChar))
                .ForMember(d => d.Mask, x=>x.MapFrom(s => s.ForUI()));
        }
    }
}
