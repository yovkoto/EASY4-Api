namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    public class BookingProductBase : BaseEntity<int>
    {
        public string productId { get; set; }

        public string hardwareId { get; set; }
    }

    [Table("Product", Schema = EntityBase.DefaultSchema)]
    public class Product : BookingProductBase
    {
        public string catId { get; set; }

        //public int orderId { get; set; }

        public virtual Order order { get; set; }

        public virtual ICollection<Option> options { get; set; }
    }

    [Table("BookedProduct", Schema = EntityBase.DefaultSchema)]
    public class BookedProduct : BookingProductBase
    {
        public int? contractId { get; set; }

        public virtual Contract contract { get; set; }

        public virtual ICollection<Option> options { get; set; }

        public bool tariffChangePossible { get; set; }

        public bool changeTariffFlag { get; set; }

        public bool renewContractFlag { get; set; }

        /// <summary>
        /// used in otelo.ec
        /// </summary>
        public virtual ICollection<HardwareContract> hardwareContracts { get; set; }
    }


    /// <summary>
    /// Represents the mobile phones a uses has booked during his contract period
    /// the one with status ACT is the last one
    /// </summary>
    [Table("HardwareContract", Schema = EntityBase.DefaultSchema)]
    public class HardwareContract : BaseEntity<int>
    {
        public int productId { get; set; }

        public virtual BookedProduct product { get; set; }

        public string name { get; set; }

        public string imei { get; set; }

        public string statusKey { get; set; }

        public DateTime? terminationDate { get; set; }
    }

    [Table("BookableProduct", Schema = EntityBase.DefaultSchema)]
    public class BookableProduct : BookingProductBase
    {
        public int? contractId { get; set; }

        public virtual Contract contract { get; set; }

        public int businessCasesId { get; set; }

        /// <summary>
        /// used for otelo to determine if allowed fr bnt or vvl
        /// </summary>
        public string context { get; set; }

        public bool isCurrent { get; set; }

        public bool requiresContractRenewal { get; set; }

        public virtual ICollection<Option> options { get; set; }

        /// <summary>
        /// used in otelo.ec
        /// </summary>
        public virtual ICollection<BookableCondition> conditions { get; set; }

        public virtual ICollection<Hardware> bookableHardware { get; set; }

        [NotMapped]
        public EBusinessCase businessCases
        {
            get { return (EBusinessCase)this.businessCasesId; }
            set { this.businessCasesId = (int)value; }
        }
    }

    [Table("BookableCondition", Schema = EntityBase.DefaultSchema)]
    public class BookableCondition : BaseEntity<int>
    {
        public int productId { get; set; }

        public virtual BookableProduct product { get; set; }

        public bool requiresContractRenewal { get; set; }

        public bool includesHardware { get; set; }
    }
}
