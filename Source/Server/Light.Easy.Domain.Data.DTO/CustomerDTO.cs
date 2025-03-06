namespace Light.Easy.Models.DTO.Booking
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;

    public class CustomerDTO : Person
    {
        public string Email { get; set; }

        public string Email2 { get; set; }

        public string Password { get; set; }

        public string CustomerId { get; set; }

        public EMarket Market { get; set; }

        public string EmailStatus { get; set; }

        /// <summary>
        /// used for: otelo
        /// </summary>
        ////2025-02-25 sm public string SecurityQuestion { get; set; }

        /// <summary>
        /// used for: otelo
        /// </summary>
        ////2025-02-25 sm public string SecurityAnswer { get; set; }

        public List<ContractDTO> Contracts { get; set; } = new List<ContractDTO>();

        public Address Address { get; set; }

        public EvnDTO Evn { get; set; }

        // public OrderDelivery Delivery { get; set; }
        public OrderBilling Billing { get; set; }

        // public OrderInstallation Inst { get; set; }
        public PaymentDTO Payment { get; set; }

        public IdentificationDTO Identification { get; set; }

        /// <summary>
        /// This model will be sent from UI
        /// </summary>
        public ConsentDTO Consent { get; set; }

        /// <summary>
        /// Willbe filled by backend api and send to UI
        /// </summary>
        public ConsentsDTO Consents { get; set; }

        public List<DocumentDTO> Documents { get; set; } = new List<DocumentDTO>();

        public Tel MobilePhone { get; set; }

        public CustomerLogin Login { get; set; }

        public List<CustomerActivityDTO> Activities { get; set; }

        public string PartyId { get; set; }

        public string ProductInventoryIdFromInstallBase { get; set; }

        public ECustomerType CustomerType { get; set; }

        public EActionDeviantOwnerType? DeviantOwner { get; set; }

        public EActionAddressType DeliveryType { get; set; }

        public bool? withRemarks { get; set; }

        public string remarksText { get; set; }

        public string RoleId { get; set; }

        [NotMapped]
        public bool SkipInstalledBase { get; set; }

        [NotMapped]
        public bool SendMtanOtelo { get; set; }
    }
}
