namespace Light.Easy.Domain.Data
{
    using System;
    using Light.Easy.Domain.Data.Base;

    public class BusinessRvnProduct : BaseEntity<Guid>
    {
        public int ProductId { get; set; }

        public string RvnId { get; set; }

        public double? DiscountPercent { get; set; }

        public int? MonthlyFee { get; set; }

        public string Sku { get; set; }
    }
}
