namespace Light.Easy.Models.DTO.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using System.Collections.Generic;

    public class CustomerDTO : Person
    {
        public string email { get; set; }

        public string email2 { get; set; }

        public string password { get; set; }

        public string customerId { get; set; }

        public EMarket market { get; set; }

        public string emailStatus { get; set; }

        /// <summary>
        /// used for: otelo
        /// </summary>
        public string securityQuestion { get; set; }

        /// <summary>
        /// used for: otelo
        /// </summary>
        public string securityAnswer { get; set; }

        public List<ContractDTO> contracts { get; set; } = new List<ContractDTO>();

        public Address address { get; set; }

        public Evn evn { get; set; }

        public OrderDelivery delivery { get; set; }

        public OrderBilling billing { get; set; }

        public OrderInstallation inst { get; set; }

        public Domain.Shared.Models.PaymentDTO payment { get; set; }

        public Identification ident { get; set; }

        /// <summary>
        /// This model will be sent from UI
        /// </summary>
        public OrderConsent consent { get; set; }

        /// <summary>
        /// Willbe filled by backend api and send to UI
        /// </summary>
        public CustomerConsents consents { get; set; }

        public List<DocumentDTO> documents { get; set; } = new List<DocumentDTO>();

        public Tel mobilePhone { get; set; }

        public CustomerLogin login { get; set; }

        public List<CustomerActivityDTO> activities { get; set; }
    }
}
