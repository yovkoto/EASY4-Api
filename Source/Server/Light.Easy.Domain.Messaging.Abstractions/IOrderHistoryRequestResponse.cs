namespace Light.Easy.Domain.Messaging.Abstractions
{
    using Light.Easy.Domain.Data.DTO;

    public interface IOrderHistoryRequestResponse
    {
        string KTMToken { get; }

        OrderHistoryDTO OrderHistory { get; }
    }
}
