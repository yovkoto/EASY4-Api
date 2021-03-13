namespace Light.Easy.Models.DTO.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;

    public class CustomerDTO : Person
    {
        public string email { get; set; }

        public string email2 { get; set; }

        public string password { get; set; }

        /// <summary>
        /// used for: otelo
        /// </summary>
        public string securityQuestion { get; set; }

        /// <summary>
        /// used for: otelo
        /// </summary>
        public string securityAnswer { get; set; }

        public IEnumerable<ContractDTO> contracts { get; set; }

        public Address address { get; set; }

        public Evn evn { get; set; }

        public OrderDelivery delivery { get; set; }

        public OrderBilling billing { get; set; }

        public OrderInstallation inst { get; set; }

        public Payment payment { get; set; }

        public Identification ident { get; set; }

        public Consent consent { get; set; }

        public Tel mobilePhone { get; set; }

        public CustomerLogin login { get; set; }
    }
}
