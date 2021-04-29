namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;

    public class Hardware : BaseEntity<int>
    {
        public string HardwareId { get; set; }

        public int ProductId { get; set; }

        public virtual BookableProduct Product { get; set; }
    }
}
