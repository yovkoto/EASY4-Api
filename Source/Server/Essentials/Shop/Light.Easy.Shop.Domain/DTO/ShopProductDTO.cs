namespace Light.Easy.Shop.Domain.DTO
{
    using Light.Easy.Domain.Shared.Models.Base;

    public class ShopProductDTO : BaseModel<int>
    {
        public int Amount { get; set; }

        public double Price { get; set; }
    }
}
