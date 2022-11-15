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

            this.CreateMap<User, UserDTO>()
                .ForMember(dest => dest.Roles, opts => opts.MapFrom(src => src.Memberships.Select(m => m.Role)));
        }
    }
}
