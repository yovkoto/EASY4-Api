using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Booking.Domain
{
    [Table("Order", Schema = BookingEntityBase.DefaultSchema)]
    public class Order : BaseEntityChanged<Guid>
    {
        public DateTime activationDate { get; set; }

        public string brandId { get; set; }

        public int activationTypeId { get; set; }

        public int processId { get; set; }

        public virtual Mnp mnp { get; set; }

        public virtual Process process { get; set; }

        public virtual InstallationSite installationSite { get; set; }

        public virtual DeliverySite deliverySite { get; set; }

        public virtual ICollection<Product> products { get; set; }

        public virtual ICollection<Step> steps { get; set; }

        [NotMapped]
        public EActivationType ActivationType {
            get { return (EActivationType)this.activationTypeId; }
            set { this.activationTypeId = (int) value; }
        }
    }
}
