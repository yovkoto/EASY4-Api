namespace Light.Easy.Web.EPM.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.Am.Domain;
    using System.Linq;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<Role, RoleDTO>();
            this.CreateMap<RoleDTO, Role>();
            this.CreateMap<AccountRegionType, AccountRegionTypeDTO>();
            this.CreateMap<AccountRegionTypeDTO, AccountRegionType>();

            this.CreateMap<RoleDTO, Membership>()
                .ForMember(dest => dest.Role, opts => opts.MapFrom(src => src));

            this.CreateMap<User, UserDTO>()
                .ForMember(dest => dest.Roles, opts => opts.MapFrom(src => src.Memberships.Select(m => m.Role)));

            this.CreateMap<UserDTO, User>()
                .ForMember(dest => dest.Memberships, opts => opts.MapFrom(src => src.Roles));

            this.CreateMap<Account, AccountDTO>();
            //.ForMember(dest => dest.Region, opts => opts.MapFrom(src => src.Region));
            this.CreateMap<AccountDTO, Account>();

        }
    }
}
