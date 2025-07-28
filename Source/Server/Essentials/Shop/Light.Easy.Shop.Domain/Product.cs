namespace Light.Easy.Shop.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Shop.Domain.Enums;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class Product : BaseEntityName<int>
    {
        public CreditDebitType CreditDebitId { get; set; }

        public ProductCategoryType CategoryId { get; set; }

        public string Description { get; set; }

        public double Price { get; set; }

        [MaxLength(30)]
        public string ArticleId { get; set; }

        public bool? Available { get; set; }

        public bool? Bookable { get; set; }

        public ICollection<OrderProduct> OrderProducts { get; set; }
    }
}
