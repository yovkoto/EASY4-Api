namespace Light.Easy.Booking.Domain.Filter
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using System;

    public class DigitalSignArchiveFilterCriteria : FilterCriteriaPagination
    {
        public string Msisdn { get; set; }

        public int? Status { get; set; }

        public DateTime? CreateDate { get; set; }

        public string Brand { get; set; }

        public EBusinessCase? BusinessCase { get; set; }

        public EActivationType? ActivationType { get; set; }
    }
}
