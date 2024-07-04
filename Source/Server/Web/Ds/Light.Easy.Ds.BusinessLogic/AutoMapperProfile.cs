namespace Light.Easy.Ds.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Data.DTO;

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            this.CreateMap<DigitalSignArchive, DigitalSignArchiveDTO>();

            this.CreateMap<DigitalSignArchiveDTO, DigitalSignArchive>()
                .ForMember(t => t.Id, s => s.Ignore());

            this.CreateMap<Easy.Domain.Shared.Models.Document, DocumentDTO>();
        }
    }
}
