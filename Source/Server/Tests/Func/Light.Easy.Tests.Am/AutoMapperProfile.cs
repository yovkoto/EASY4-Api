namespace Light.Easy.Tests.Am
{
    using AutoMapper;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Filter;
    using System.Collections.Generic;
    using System.Linq;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<User, UserDTO>()
                .ForMember(dest => dest.Roles, opts => opts.MapFrom(src => src.TypeId == 2 ?
                    new List<string>(src.Memberships.Select(m => m.Role.Name).ToList())
                    {
                        src.Position.Name
                    }
                    : new List<string>(src.Memberships.Select(m => m.Role.Name).ToList())))
                .ReverseMap();

            this.CreateMap<UserDTO, UserLoginDTO>();
            this.CreateMap<User, UserResetPasswordDTO>();

            this.CreateMap<Account, AccountDTO>();
            this.CreateMap<AccountDTO, Account>();

            this.CreateMap<PortalAccessRulesDTO, PortalAccessRules>();
            this.CreateMap<PortalAccessRules, PortalAccessRulesDTO>();
            this.CreateMap<PortalAccessRules, LinqPortalAccessFilterModel>();

            this.CreateMap<Session, SessionDTO>();
        }
    }
}
