namespace Light.Easy.Booking.Domain
{
    using System;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;

    public class DeliverySite : BaseEntityPersonAddress<int>
    {
        public Guid OrderId { get; set; }

        public DateTime? DeliveryDate { get; set; }

        public string CallbackTime { get; set; }

        public string Tel { get; set; }

        [Parent]
        public virtual Order Order { get; set; }
    }

    public class InstallationSite : BaseEntityAddress<int>
    {
        public Guid OrderId { get; set; }

        public string Tel { get; set; }

        [Parent]
        public virtual Order Order { get; set; }
    }
}
