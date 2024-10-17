using System;

namespace Light.Easy.Domain.Shared.Models
{
    public class OrderInstallation : Address
    {
        public Guid OrderId { get; set; }

        public string ApartmentLocation { get; set; }

        public string Details { get; set; }

        public string EntranceLocation { get; set; }

        public string OwnershipStatus { get; set; }

        public string Floor { get; set; }

        public int HomeLocation { get; set; }

        public int HomePosition { get; set; }

        public int HomeType { get; set; }

        public string HomeId { get; set; }

        public Tel Tel { get; set; }

        public Address Address { get; set; }
    }
}
