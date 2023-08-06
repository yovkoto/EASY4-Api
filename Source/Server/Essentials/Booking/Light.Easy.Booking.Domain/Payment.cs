namespace Light.Easy.Booking.Domain
{
    using System.Text.Json.Serialization;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;

    public class Payment : BaseEntity<int>
    {
        public int TypeId { get; set; }

        public string Iban { get; set; }

        public string Owner { get; set; }

        public int CustomerId { get; set; }

        [Parent]
        public virtual Customer Customer { get; set; }

        [JsonIgnore]
        public EPaymentType Type
        {
            get { return (EPaymentType)this.TypeId; }
            set { this.TypeId = (int)value; }
        }
    }
}
