namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Hardware", Schema = EntityBase.DefaultSchema)]
    public class Hardware : BaseEntity<int>
    {
        public string HardwareId { get; set; }

        public int ProductId { get; set; }

        public virtual BookableProduct Product { get; set; }
    }
}
