namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Attributes;
    using System;

    public class OrderConfig : OrderConfigDTO
    {
        public OrderConfig()
            : base()
        {
        }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public DateTime? Birthday { get; set; }

        public int? SalutationId { get; set; }

        [Parent]
        public virtual Order Order { get; set; }

        public override string GetKey() => $"{this.Id}{Light.Easy.Domain.Common.Defaults.DefaultKeySeparator}{this.OrderId}";
    }
}
