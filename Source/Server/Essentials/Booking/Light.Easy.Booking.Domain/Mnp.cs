namespace Light.Easy.Booking.Domain
{
    using System;
    using System.Text.Json.Serialization;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;

    public class Mnp : BaseEntity<Guid> // BaseEntityCreatedChanged<Guid>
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

        [JsonIgnore]
        public EPortationType Type
        {
            get { return (EPortationType)this.TypeId; } set { this.TypeId = (int)value; }
        }
    }
}
