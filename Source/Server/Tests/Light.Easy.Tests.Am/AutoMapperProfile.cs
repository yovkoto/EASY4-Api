namespace Light.Easy.Tests.Am
{
    using AutoMapper;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.Am.Domain;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<User, UserDTO>(); // Configure other mappings as needed
            this.CreateMap<Account, AccountDTO>();
            this.CreateMap<AccountDTO, Account>();
        }
    }
}
