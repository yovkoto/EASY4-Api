namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    public class BookingProductBase : BaseEntity<int>
    {
        public string ProductId { get; set; }

        public string HardwareId { get; set; }
    }

    [Table("Product", Schema = EntityBase.DefaultSchema)]
    public class Product : BookingProductBase
    {
        public string CatId { get; set; }

        //public int orderId { get; set; }

        public virtual Order Order { get; set; }

        public virtual ICollection<Option> Options { get; set; }
    }

    [Table("BookedProduct", Schema = EntityBase.DefaultSchema)]
    public class BookedProduct : BookingProductBase
    {
        public int? ContractId { get; set; }

        public virtual Contract Contract { get; set; }

        public virtual ICollection<Option> Options { get; set; }

        public bool TariffChangePossible { get; set; }

        public bool ChangeTariffFlag { get; set; }

        public bool RenewContractFlag { get; set; }

        /// <summary>
        /// used in otelo.ec
        /// </summary>
        public virtual ICollection<HardwareContract> HardwareContracts { get; set; }
    }


    /// <summary>
    /// Represents the mobile phones a uses has booked during his contract period
    /// the one with status ACT is the last one
    /// </summary>
    [Table("HardwareContract", Schema = EntityBase.DefaultSchema)]
    public class HardwareContract : BaseEntity<int>
    {
        public int? BasicFee { get; set; }

        public int ProductId { get; set; }

        public virtual BookedProduct Product { get; set; }

        public string Name { get; set; }

        public string Imei { get; set; }

        public string StatusKey { get; set; }

        public DateTime? TerminationDate { get; set; }
    }

    [Table("BookableProduct", Schema = EntityBase.DefaultSchema)]
    public class BookableProduct : BookingProductBase
    {
        public int? ContractId { get; set; }

        public virtual Contract Contract { get; set; }

        public int BusinessCasesId { get; set; }

        /// <summary>
        /// used for otelo to determine if allowed fr bnt or vvl
        /// </summary>
        public string Context { get; set; }

        public bool IsCurrent { get; set; }

        public bool RequiresContractRenewal { get; set; }

        public virtual ICollection<Option> Options { get; set; }

        /// <summary>
        /// used in otelo.ec
        /// </summary>
        public virtual ICollection<BookableCondition> Conditions { get; set; }

        public virtual ICollection<Hardware> BookableHardware { get; set; }

        [NotMapped]
        public EBusinessCase BusinessCases
        {
            get { return (EBusinessCase)this.BusinessCasesId; }
            set { this.BusinessCasesId = (int)value; }
        }
    }

    [Table("BookableCondition", Schema = EntityBase.DefaultSchema)]
    public class BookableCondition : BaseEntity<int>
    {
        public int ProductId { get; set; }

        public virtual BookableProduct Product { get; set; }

        public bool RequiresContractRenewal { get; set; }

        public bool IncludesHardware { get; set; }
    }
}
