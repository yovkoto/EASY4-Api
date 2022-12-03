namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System.ComponentModel.DataAnnotations.Schema;

    public class AccountDTO : BaseModelContext<int>, IContainsError
    {
        public int Level { get; set; }

        public string ParentId { get; set; }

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
    }
}
