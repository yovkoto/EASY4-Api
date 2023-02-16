namespace Light.Easy.Shop.Domain.RequestModels
{
    using Light.Easy.Shop.Domain.Enums;

    public class ChangeOrderStatusRequest
    {
        public EOrderStatus StatusId { get; set; }

        public string Text { get; set; }
    }
}
