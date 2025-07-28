namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using System.Collections.Generic;

    public class DigitalSignArchiveResponse : FilterResponse
    {
        public List<DigitalSignArchiveDTO> DigitalSignArchives { get; set; }
    }
}
