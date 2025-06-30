namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;
    using System;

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

        public string ApartmentLocation { get; set; }

        public string Details { get; set; }

        public string EntranceLocation { get; set; }

        public string Floor { get; set; }

        public int HomeLocation { get; set; }

        public int HomePosition { get; set; }

        public int HomeType { get; set; }

        public string HomeId { get; set; }

        public string OwnershipStatus { get; set; }

        [Parent]
        public virtual Order Order { get; set; }
    }
}
