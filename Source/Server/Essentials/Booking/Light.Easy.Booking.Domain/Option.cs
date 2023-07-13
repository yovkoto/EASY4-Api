namespace Light.Easy.Booking.Domain
{
    using System;
    using Light.Easy.Domain.Data.Base;

    public class Option : BaseEntity<int>
    {
        public string OptionId { get; set; }

        public int PromotionType { get; set; }

        public string PromotionContext { get; set; }

        public int? ProductId { get; set; }

        public int? BookableProductId { get; set; }

        public int? BookedProductId { get; set; }

        public DateTime? BookingDate { get; set; }

        public virtual Product Product { get; set; }

        public virtual BookedProduct BookedProduct { get; set; }

        public virtual BookableProduct BookableProduct { get; set; }
    }
}
