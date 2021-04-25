namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Option", Schema = EntityBase.DefaultSchema)]
    public class Option : BaseEntity<int>
    {
        public string OptionId { get; set; }

        public int PromotionType { get; set; }

        public string PromotionContext { get; set; }

        public int? ProductId { get; set; }

        public int? BookableProductId { get; set; }

        public int? BookedProductId { get; set; }

        // will hold the context of otelo.promotion
        public string Context { get; set; }

        public DateTime? BookingDate { get; set; }

        public virtual Product Product { get; set; }

        public virtual BookedProduct BookedProduct { get; set; }

        public virtual BookableProduct BookableProduct { get; set; }
    }
}
