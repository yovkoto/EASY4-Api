namespace Light.Easy.Models.DTO.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using System;

    public class CustomerDTO : Person
    {
        public ESalutation salutation { get; set; }

        public string email { get; set; }

        public string email2 { get; set; }

        public string password { get; set; }

        public string securityQuestion { get; set; }

        public string securityAnswer { get; set; }

        public Address address { get; set; }

        public Evn evn { get; set; }

        public OrderDelivery delivery { get; set; }

        public OrderInstallation inst { get; set; }

        public Mnp mnp { get; set; }

        public Payment payment { get; set; }

        public Identification ident { get; set; }

        public Consent consent { get; set; }
    }
}
