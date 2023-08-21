namespace Light.Easy.Shop.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;

    public class OrderProduct : BaseEntity<int>
    {
        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public double Amount { get; set; }

        public double Price { get; set; }

        public double TotalPrice { get; set; }

        [Parent]
        public virtual Product Product { get; set; }

        [Parent]
        public virtual Order Order { get; set; }
    }
}
