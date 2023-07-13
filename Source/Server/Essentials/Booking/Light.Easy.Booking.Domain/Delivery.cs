namespace Light.Easy.Booking.Domain
{
    using System;
    using Light.Easy.Domain.Data.Base;

    public class DeliverySite : BaseEntityAddress<int>
    {
        public Guid OrderId { get; set; }

        public virtual Order Order { get; set; }
    }

    public class InstallationSite : BaseEntityAddress<int>
    {
        public Guid OrderId { get; set; }

        public virtual Order Order { get; set; }
    }
}
