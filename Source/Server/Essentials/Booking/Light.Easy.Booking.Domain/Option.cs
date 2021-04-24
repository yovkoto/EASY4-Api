namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Option", Schema = EntityBase.DefaultSchema)]
    public class Option : BaseEntity<int>
    {
        public string optionId { get; set; }

        public int promotionType { get; set; }

        public string promotionContext { get; set; }

        public int? productId { get; set; }

        public int? bookableProductId { get; set; }

        public int? bookedProductId { get; set; }

        // will hold the context of otelo.promotion
        public string context { get; set; }

        public DateTime? bookingDate { get; set; }

        public virtual Product product { get; set; }

        public virtual BookedProduct bookedProduct { get; set; }

        public virtual BookableProduct bookableProduct { get; set; }
    }
}
