namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;
    using System;

    public class DeliverySite : BaseEntityAddress<int>
    {
        public Guid OrderId { get; set; }

        [Parent]
        public virtual Order Order { get; set; }
    }

    public class InstallationSite : BaseEntityAddress<int>
    {
        public Guid OrderId { get; set; }

        [Parent]
        public virtual Order Order { get; set; }
    }
}
