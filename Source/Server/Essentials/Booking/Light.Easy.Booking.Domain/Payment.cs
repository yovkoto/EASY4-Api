namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Text.Json.Serialization;

    [Table("Payment", Schema = EntityBase.DefaultSchema)]
    public class Payment : BaseEntity<int>
    {
        public int TypeId { get; set; }

        public string Iban { get; set; }

        public string Owner { get; set; }

        public int CustomerId { get; set; }

        public virtual Customer Customer { get; set; }

        [NotMapped]
        [JsonIgnore]
        public EPaymentType Type
        {
            get { return (EPaymentType)this.TypeId; }
            set { this.TypeId = (int)value; }
        }
    }
}
