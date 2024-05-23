namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;

    public class Consent : BaseEntity<int>
    {
        public bool? Advertising { get; set; }

        public bool? ShareData { get; set; }

        public bool? ContractTerms { get; set; }

        public int CustomerId { get; set; }

        [Parent]
        public virtual Customer Customer { get; set; }
    }
}
