namespace Light.Easy.Models.DTO.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using System;

    public class CustomerDTO
    {
        public ESalutation Salutation { get; set; }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public string Email { get; set; }

        public string Email2 { get; set; }

        public string Password { get; set; }

        public string Nationality { get; set; }

        public DateTime Birthday { get; set; }

        public Address Address { get; set; }

        public Evn Evn { get; set; }

        public OrderDelivery Delivery { get; set; }

        public OrderInstallation Inst { get; set; }

        public Mnp Mnp { get; set; }
    }
}
