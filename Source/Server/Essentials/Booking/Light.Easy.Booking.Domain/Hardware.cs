namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Hardware", Schema = EntityBase.DefaultSchema)]
    public class Hardware : BaseEntity<int>
    {
        public string hardwareId { get; set; }

        public int productId { get; set; }

        public virtual BookableProduct product { get; set; }
    }
}
