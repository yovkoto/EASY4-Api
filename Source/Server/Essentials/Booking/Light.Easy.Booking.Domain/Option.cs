namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;
    using System;

    public class Option : BaseEntity<int>
    {
        public string OptionId { get; set; }

        /// <summary>
        /// will contain the parent of a cable sub element
        /// </summary>
        public string ParentId { get; set; }

        public int PromotionType { get; set; }

        public string PromotionContext { get; set; }

        public int? ProductId { get; set; }

        public int? BookableProductId { get; set; }

        public int? BookedProductId { get; set; }

        public DateTime? BookingDate { get; set; }

        [Parent]
        public virtual Product Product { get; set; }

        [Parent]
        public virtual BookedProduct BookedProduct { get; set; }

        [Parent]
        public virtual BookableProduct BookableProduct { get; set; }
    }
}
