namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static Light.Easy.Domain.Common.Constants;

    public class BookingProductBase : BaseEntity<int>
    {
        public string ProductId { get; set; }

        public string HardwareId { get; set; }
    }

    public class Product : BookingProductBase
    {
        public string CatId { get; set; }

        [Parent]
        public virtual Order Order { get; set; }

        public virtual ICollection<Option> Options { get; set; }

        public Tree GetTree()
        {
            List<Tree> children = new List<Tree>();

            Tree h = new Tree(this.HardwareId);

            foreach (var o in this.Options)
            {
                h.Children.Add(this.GetOptionTree(o));
            }

            var t = new Tree(this.ProductId)
            {
                Children = this.Order.BrandId == BrandKeys.Cable || this.Order.BrandId == BrandKeys.Unity ? h.Children : new List<Tree>() { h }
            };

            return t;
        }

        private Tree GetOptionTree(Option current)
        {
            var t = new Tree(current.OptionId);

            var childs = this.Options.Where(x => x.ParentId == current.OptionId).ToList();

            if (childs.Count > 0)
            {
                foreach (var c in childs)
                {
                    t.Children.Add(this.GetOptionTree(c));
                }
            }

            return t;
        }
    }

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

        public EBusinessCase BusinessCases
        {
            get { return (EBusinessCase)this.BusinessCasesId; }
            set { this.BusinessCasesId = (int)value; }
        }
    }

    public class BookableCondition : BaseEntity<int>
    {
        public int ProductId { get; set; }

        public virtual BookableProduct Product { get; set; }

        public bool RequiresContractRenewal { get; set; }

        public bool IncludesHardware { get; set; }
    }
}
