namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Cable.Domain.Response;

    public interface IOrdersResponseMessage
    {
        string Error { get; set; }

        OrderResponse OrdersIds { get; set; }
    }
}
