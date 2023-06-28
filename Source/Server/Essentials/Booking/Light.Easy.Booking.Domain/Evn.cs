namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;
    using System.Text.Json.Serialization;

    public class Evn : BaseEntity<int>
    {
        public int EvnTypeId { get; set; }

        public int BillingTypeId { get; set; }

        public string Iban { get; set; }

        public string Owner { get; set; }

        public int CustomerId { get; set; }

        [Parent]
        public virtual Customer Customer { get; set; }

        [JsonIgnore]
        public EEvnType Type
        {
            get { return (EEvnType)this.EvnTypeId; }
            set { this.EvnTypeId = (int)value; }
        }

        [JsonIgnore]
        public EEvnType BillingType
        {
            get { return (EEvnType)this.BillingTypeId; }
            set { this.BillingTypeId = (int)value; }
        }
    }
}
