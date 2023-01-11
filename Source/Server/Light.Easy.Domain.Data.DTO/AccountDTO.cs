namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System.ComponentModel.DataAnnotations;

    public class AccountDTO : BaseModelContext<int>, IContainsError
    {
        [Range(1, 3, ErrorMessage = "The value of the Level field must be 1, 2 or 3")]
        public int Level { get; set; }

        public string ParentId { get; set; }

        [StringLength(8, MinimumLength = 8, ErrorMessage = "The Void field must be exactly 8 characters long")]
        [RegularExpression("^.*^([0-9]+)$", ErrorMessage = "The Void field must be numeric")]
        public string Void { get; set; }

        public string Email { get; set; }

        public string Fon { get; set; }

        public int StatusId { get; set; }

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

        public bool BookVodafone { get; set; }

        public bool BookOtelo { get; set; }

        public bool BookCable { get; set; }

        public bool BookDsl { get; set; }

        public bool BookTivano { get; set; }

        public bool BookCallya { get; set; }

        /// <summary>
        /// Both Sf fieldsa are used for the mapping to an AccountBookingPackage
        /// </summary>
        public string SfForm { get; set; }
        public string SfType { get; set; }

        public string RegionId { get; set; }

        [Required]
        public Address Address { get; set; }
    }

    public class AccountPropertiesDTO : BaseModelContext<string>, IContainsError
    {
        public bool BookVodafone { get; set; }

        public bool BookOtelo { get; set; }

        public bool BookCable { get; set; }

        public bool BookDsl { get; set; }

        public bool BookTivano { get; set; }

        public bool BookCallya { get; set; }

        public bool BookBusiness { get; set; }

        public bool NbaAllowed { get; set; }

        public bool VfVvlHardware { get; set; }

        public bool ParkingEnabled { get; set; }

        /// <summary>
        /// 2022-01-10 sm if true - the employees of account need to put mtan upon customerlogin
        /// </summary>
        public bool TanAuthExtCustomer { get; set; }
    }
}
