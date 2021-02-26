namespace Light.Easy.Models.DTO.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using System;

    public class CustomerDTO
    {
        public ESalutation salutation { get; set; }

        public string firstname { get; set; }

        public string surname { get; set; }

        public string email { get; set; }

        public string email2 { get; set; }

        public string password { get; set; }

        public string nationality { get; set; }

        public DateTime birthday { get; set; }

        public Address address { get; set; }

        public Evn evn { get; set; }

        public OrderDelivery delivery { get; set; }

        public OrderInstallation inst { get; set; }

        public Mnp mnp { get; set; }
    }
}
