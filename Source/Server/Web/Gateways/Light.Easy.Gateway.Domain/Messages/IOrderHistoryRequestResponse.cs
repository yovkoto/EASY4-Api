namespace Light.Easy.Gateway.Domain.Messages
{
    using Light.Easy.Domain.Data.DTO;

    public interface IOrderHistoryRequestResponse
    {
        OrderHistoryDTO OrderHistory { get; }
    }
}
