namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Order", Schema = EntityBase.DefaultSchema)]
    public class Order : BaseEntityCreatedChanged<Guid>
    {
        public Order() : base() { }

        public DateTime? activationDate { get; set; }

        public string brandId { get; set; }

        public string msisdn { get; set; }

        public string imei { get; set; }

        public string activationCode { get; set; }

        public int activationTypeId { get; set; }

        //public int processId { get; set; }

        public virtual Mnp mnp { get; set; }

        public virtual InstallationSite installationSite { get; set; }

        public virtual DeliverySite deliverySite { get; set; }

        public virtual Contract contract { get; set; }

        public virtual ICollection<Product> products { get; set; }

        public virtual ICollection<Step> steps { get; set; }

        public virtual ICollection<Document> documents { get; set; }

        [NotMapped]
        public EActivationType ActivationType
        {
            get { return (EActivationType)this.activationTypeId; }
            set { this.activationTypeId = (int)value; }
        }
    }
}
