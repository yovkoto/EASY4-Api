namespace Light.Easy.Shop.Domain.RequestModels
{
    using Light.Easy.Shop.Domain.Enums;

    public class ChangeOrderStatusRequest
    {
        public OrderStatus StatusId { get; set; }
    }
}
