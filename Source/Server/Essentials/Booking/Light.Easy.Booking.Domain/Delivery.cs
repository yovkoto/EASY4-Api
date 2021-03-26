namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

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
