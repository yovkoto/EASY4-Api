namespace Light.Easy.Web.Cable.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Domain.Shared.Models;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<Address, AddressResponse>();

            this.CreateMap<Easy.Domain.Shared.Models.Address, Light.Easy.Cable.Domain.Model.Address>();
        }
    }
}
