namespace Light.Easy.Web.EPM.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Data.DTO.Vodafone;
    using Light.Easy.Web.Am.Domain;
    using System.Linq;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<VodafoneController, ControllerDTO>();
            this.CreateMap<ControllerDTO, VodafoneController>();

            this.CreateMap<UserTan, TanDTO>()
                .ForMember(d => d.Code, s => s.MapFrom(x => x.Tan));

            this.CreateMap<TanDTO, UserTan>();

            this.CreateMap<Role, RoleDTO>();
            this.CreateMap<RoleDTO, Role>();
            this.CreateMap<Account, AccountDTO>();
            this.CreateMap<AccountDTO, Account>();
            this.CreateMap<AccountRegionType, AccountRegionTypeDTO>();
            this.CreateMap<AccountRegionTypeDTO, AccountRegionType>();

            this.CreateMap<RoleDTO, Membership>()
                .ForMember(dest => dest.Role, opts => opts.MapFrom(src => src));

            this.CreateMap<User, UserDTO>()
                .ForMember(dest => dest.Roles, opts => opts.MapFrom(src => src.Memberships.Select(m => m.Role)));

            this.CreateMap<UserDTO, User>()
                .ForMember(dest => dest.Memberships, opts => opts.MapFrom(src => src.Roles));
        }
    }
}
