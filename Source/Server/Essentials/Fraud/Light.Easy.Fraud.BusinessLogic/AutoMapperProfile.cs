namespace Light.Easy.Fraud.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Domain.Common;
    using Light.Easy.Fraud.Domain.Model;
    using Light.Easy.Fraud.Domain.Mongo;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<PasswordMaskValidate, FraudEntity>();

            this.CreateMap<PasswordMaskValidate, CustomerPassword>();

            this.CreateMap<PasswordMaskCreate, CustomerPassword>();

            this.CreateMap<PasswordMaskCreate, PasswordMask>();

            this.CreateMap<PasswordMaskValidate, PasswordMask>();

            this.CreateMap<CustomerPassword, PasswordMaskResponse>()
                .ForMember(d => d.MaskChar, x => x.MapFrom(s => CustomerPassword.MaskChar))
                .ForMember(d => d.Mask, x => x.MapFrom(s => s.ForUI()));

            this.CreateMap<MsisdnModel, CustomerPassword>()
                .ForMember(d => d.Username, x => x.MapFrom(s => s.Username))
                .ForMember(d => d.Brand, x => x.MapFrom(s => MsisdnModel.BrandAll))
                .ForMember(d => d.Creator, x => x.MapFrom(s => Defaults.DummyVoid));
        }
    }
}
