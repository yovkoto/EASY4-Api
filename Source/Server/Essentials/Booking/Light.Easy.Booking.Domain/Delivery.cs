using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Booking.Domain
{
    [Table("DeliverySite", Schema = EntityBase.DefaultSchema)]
    public class DeliverySite : BaseEntityAddress<int>
    {
        public Guid orderId { get; set; }

        public virtual Order order { get; set; }
    }

    [Table("InstallationSite", Schema = EntityBase.DefaultSchema)]
    public class InstallationSite : BaseEntityAddress<int>
    {
        public Guid orderId { get; set; }

        public virtual Order order { get; set; }
    }
}
