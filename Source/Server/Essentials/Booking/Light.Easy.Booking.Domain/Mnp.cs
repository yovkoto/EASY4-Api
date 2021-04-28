namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Text.Json.Serialization;

    [Table("Mnp", Schema = EntityBase.DefaultSchema)]
    public class Mnp : BaseEntity<int>
    {
        public Guid OrderId { get; set; }

        public int TypeId { get; set; }

        public string Network { get; set; }

        public string Provider { get; set; }

        public bool DifferentCustomer { get; set; }

        public int SalutationId { get; set; }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public DateTime? Birthday { get; set; }

        public virtual Order Order { get; set; }

        [NotMapped]
        [JsonIgnore]
        public EPortationType Type { get { return (EPortationType)this.TypeId; } set { this.TypeId = (int)value; } }
    }
}
