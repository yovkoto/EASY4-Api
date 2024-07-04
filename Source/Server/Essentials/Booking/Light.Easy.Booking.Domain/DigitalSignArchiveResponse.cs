namespace Light.Easy.Booking.Domain
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;

    public class DigitalSignArchiveResponse : FilterResponse
    {
        public List<DigitalSignArchiveDTO> DigitalSignArchives { get; set; }
    }
}
