using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Am.Domain
{
    public class Account : BaseEntityAddressChangedCreated<int>
    {
        public int Level { get; set; }

        public string ParentId { get; set; }

        public string Void { get; set; }

        public string Name { get; set; }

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

        public int RegionId { get; set; }

        public virtual AccountRegionType Region { get; set; }
    }
}
