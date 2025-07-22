namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Account : BaseEntityAddressChangedByCreated<string>, ILogHistory, IEntityAuto, IMongoLogEntity
    {
        public int Level { get; set; }

        public string ParentId { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Fon { get; set; }

        public string RmsId { get; set; }

        public string Vpkn { get; set; }

        public string Fnvoid { get; set; }

        public string UnitySalesId { get; set; }

        /// <summary>
        /// Vodafone status - AK, MZ, OZ
        /// </summary>
        public string StatusCode { get; set; }

        public float? Latitude { get; set; }

        public float? Longitude { get; set; }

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

        public int AccountTypeId { get; set; }

        /// <summary>
        /// in e3: account_since
        /// </summary>
        public DateTime? RegistrationDate { get; set; }

        public virtual AccountType AccountType { get; set; }

        public virtual AccountRegionType RegionType { get; set; }

        public virtual AccountStatusType StatusType { get; set; }

        public virtual AccountEposConfig Epos { get; set; }

        public virtual AccountProperties Properties { get; set; }

        public virtual ICollection<AccessIp> AccessIps { get; set; }

        [NotMapped]
        public string EntityData { get; set; }

        [NotMapped]
        public DateTime Timestamp { get; set; }
    }

    public enum EAccountLevel
    {
        level0 = 0,
        level1 = 1,
        level2 = 2,
        level3 = 3,
        max = 3
    }
}
