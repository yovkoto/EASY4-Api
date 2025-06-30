namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Order : BaseEntityCreatedChanged<Guid>
    {
        public Order()
            : base()
        {
        }

        public DateTime? ActivationDate { get; set; }

        public string BrandId { get; set; }

        public Guid ProcessId { get; set; }

        public int ActivationTypeId { get; set; }

        public string EposId { get; set; }

        public int BusinessCaseId { get; set; }

        public string PromoCode { get; set; }

        /// <summary>
        /// Gets or sets the id of the order.activity e.g. nba or base.
        /// </summary>
        public string ActivityId { get; set; }

        /// <summary>
        /// asap, contractEnd etc.
        /// </summary>
        public int? PortationTypeId { get; set; }

        /// <summary>
        /// used for cabel - single, multiple, later.
        /// </summary>
        public int? PortationNumberTypeId { get; set; }

        public int? MnpCustomerId { get; set; }

        public int? AccessOwnerId { get; set; }

        public int DeliveryTypeId { get; set; }

        /// <summary>
        /// Represents the <see cref="EposContractId"/>.
        /// </summary>
        public string Key { get; set; }

        public int? CommissionPoints { get; set; }

        public EExcludeXmlProps? ExcludeXmlProps { get; set; }

        public virtual Customer MnpCustomer { get; set; }

        public virtual Customer AccessOwner { get; set; }

        public virtual InstallationSite InstallationSite { get; set; }

        public virtual DeliverySite DeliverySite { get; set; }

        public virtual Contract Contract { get; set; }

        public virtual ICollection<Product> Products { get; set; }

        public virtual ICollection<Step> Steps { get; set; }

        public virtual ICollection<OrderConfig> Config { get; set; }

        public virtual ICollection<OrderHistory> History { get; set; }

        public virtual ICollection<OrderArticle> Articles { get; set; }

        public virtual ICollection<Document> Documents { get; set; }

        public EActivationType ActivationType
        {
            get { return (EActivationType)this.ActivationTypeId; }
            set { this.ActivationTypeId = (int)value; }
        }

        public EBusinessCase BusinessCase
        {
            get { return (EBusinessCase)this.BusinessCaseId; }
            set { this.BusinessCaseId = (int)value; }
        }

        [NotMapped]
        public bool CanUpdate
        {
            get
            {
                if (this.Contract != null)
                {
                    if (this.Contract.BookingDate.HasValue)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        public Tree GetTree()
        {
            Tree t = new Tree();

            foreach (var p in this.Products)
            {
                t.Children.Add(p.GetTree());
            }

            return t;
        }
    }
}
