using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Booking.Domain
{
    [Table("DeliverySite", Schema = BookingEntityBase.DefaultSchema)]
    public class DeliverySite : BaseEntityAddress<int>
    {
        public int orderId { get; set; }

        public virtual Order order { get; set; }
    }

    [Table("InstallationSite", Schema = BookingEntityBase.DefaultSchema)]
    public class InstallationSite : DeliverySite
    {
    }
}
