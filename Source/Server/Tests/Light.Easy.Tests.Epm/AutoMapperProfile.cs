namespace Light.Easy.Tests.Epm
{
    using AutoMapper;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<ProductProperty, PropertyDTO>(); // Configure other mappings as needed
        }
    }
}
