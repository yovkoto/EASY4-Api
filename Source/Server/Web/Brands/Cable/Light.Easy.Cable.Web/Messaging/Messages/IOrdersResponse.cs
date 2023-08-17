namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Cable.Domain.Response;

    public interface IOrdersResponse : ICableBaseMessage
    {
        OrderResponse OrdersIds { get; set; }

        string Error { get; set; }
    }
}
