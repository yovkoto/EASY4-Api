namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common.Attributes;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Attributes;
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;

    public class AccountFitStructure : AccountFitLevel
    {
        /// <summary>
        /// 2023-05-09 sm - added for GetStructure
        /// </summary>
        public int Level { get; set; }
    }

    public class AccountFitLevel : AccountFit
    {
        public string VoidL1 { get; set; }

        public string VoidL2 { get; set; }
    }

    public class AccountFit
    {
        /// <summary>
        /// Gets or sets Id.
        /// </summary>
        public string Id { get; set; }
    }

    public class AccountStatusDTO : BaseModelContext<int>, IContainsError
    {
        public string Void { get; set; }

        public string StatusCode { get; set; }
    }

    public class AccountFilterResult : AccountDTO
    {
        public string VoidL1 { get; set; }

        public string VoidL2 { get; set; }
    }

    public class AccountDTO : AccountBaseDTO
    {
        public string ParentId { get; set; }

        [StringLength(8, MinimumLength = 8, ErrorMessage = "The Void field must be exactly 8 characters long")]
        [RegularExpression("^.*^([0-9]+)$", ErrorMessage = "The Void field must be numeric")]
        public string Void { get; set; }

        public string Email { get; set; }

        public string Fon { get; set; }

        public string RmsId { get; set; }

        public string Vpkn { get; set; }

        public string Fnvoid { get; set; }

        public string UnitySalesId { get; set; }

        /// <summary>
        /// AK, MZ, OZ
        /// </summary>
        public string StatusCode { get; set; }

        public float? Latitude { get; set; }

        public float? Longitude { get; set; }

        // public bool BookVodafone { get; set; }

        // public bool BookOtelo { get; set; }

        // public bool BookCable { get; set; }

        // public bool BookDsl { get; set; }

        // public bool BookTivano { get; set; }

        // public bool BookCallya { get; set; }

        // public bool BookUnity { get; set; }
        public DateTime? RegistrationDate { get; set; }

        /// <summary>
        /// Both Sf fieldsa are used for the mapping to an AccountBookingPackage
        /// </summary>
        public string SfForm { get; set; }

        public string SfType { get; set; }

        public string KamName { get; set; }

        public string VbName { get; set; }

        public string VlName { get; set; }

        public string ControllerId { get; set; }

        public string KamControllerId { get; set; }

        public string RegionId { get; set; }

        public string RegionText { get; set; }

        public int AccountTypeId { get; set; }

        [Required]
        public Address Address { get; set; }

        public AccountPropertiesDTO Properties { get; set; }

        public AccountEposDTO Epos { get; set; }

        // 2023-03-28 sm - added for bo.structure
        public IEnumerable<AccountAddressDTO> Parents { get; set; }

        [NotMapped]
        public dynamic VAccountBooking { get; set; }
    }

    public class AccountPropertiesDTO : BaseModelContext<string>, IContainsError
    {
        // 2023-04-12 sm - added
        [HistoryCompare(Exclude = true)]
        public DateTime? BookManualDate { get; set; }

        public bool BookVodafone { get; set; }

        public bool BookOtelo { get; set; }

        public bool BookCable { get; set; }

        public bool BookDsl { get; set; }

        public bool BookTivano { get; set; }

        public bool BookUnity { get; set; }

        public bool TanAuthExCustomer { get; set; }

        public bool BookCallya { get; set; }

        public bool BookBusiness { get; set; }

        public bool NbaAllowed { get; set; }

        /// <summary>
        /// if true one can sign a document digitally in frontend.
        /// </summary>
        public bool DigitalSignAllowed { get; set; }

        public bool BookVfBusinessBrand { get; set; }

        public bool VfVvlHardware { get; set; }

        public bool ParkingEnabled { get; set; }

        /// <summary>
        /// 2022-01-17 vg will set the timestamp when ex cust login with a tan was allowed from the BO tool
        /// </summary>
        public DateTime? TanAuthDateSet { get; set; }

        /// <summary>
        /// 2022-01-17 vg if true-> we will open PAPI functionality for checking exesting orders state
        /// </summary>
        public bool KabelOrderState { get; set; }

        /// <summary>
        /// 2022-01-17 vg if true-> in VF we will open the chance for booking a phone as hardware from activation businesscase
        /// </summary>
        public bool BookHardwarelistBNTmnpDCS { get; set; }

        /// <summary>
        /// 2022-01-17 vg -> will block dealers from trying to log more than 100 customers, if value is 0 then no blocking is applyed
        /// </summary>
        public int FraudCounter { get; set; }

        /// <summary>
        /// 2022-01-17 vg -> if true we will check if PAPI address from availability check is a buv address, we will mark the brand in yellow
        /// </summary>
        public bool BuvLimit { get; set; }

        /// <summary>
        /// 2022-01-17 vg -> after a contract activation if true we will give the delaer the possibility to write a remark on the contract
        /// </summary>
        public bool FreeTextCMallowed { get; set; }

        public string Comment { get; set; }

        public string ChangedByUsername { get; set; }

        [CodeRemoval]
        /// <summary>
        /// if on we will login a customer without a password for now only in vf
        /// </summary>
        public bool CustomerLoginNoPass { get; set; }

        /// <summary>
        /// 2023-11-08 sm - replacement for CustomerLoginNoPass.
        /// </summary>
        public int FraudRules { get; set; }
    }

    public enum EFraudRules
    {
        Undefiend = 0,
        Vf = 1,
        Vfb = 2,
        Otelo = 4,
        Dsl = 8,
        Skip = 1024,
    }

    public class AccountAddressDTO : AccountBaseDTO
    {
        public Address Address { get; set; }
    }

    public class AccountBaseDTO : BaseModelContext<string>, IContainsError
    {
        [Range(1, 3, ErrorMessage = "The value of the Level field must be 1, 2 or 3")]
        public int Level { get; set; }

        public EAccountLevel AccountLevel
        {
            get { return (EAccountLevel)this.Level; }

            set { this.Level = (int)value; }
        }
    }

    public class AccountNDC
    {
        public string Cc { get; set; }

        public string Ndc { get; set; }

        public string Sn { get; set; }
    }

    public class AccountEposDTO : BaseModelContext<string>, IContainsError
    {
        public Address Address { get; set; }

        public AccountNDC Tel { get; set; }
    }
}
