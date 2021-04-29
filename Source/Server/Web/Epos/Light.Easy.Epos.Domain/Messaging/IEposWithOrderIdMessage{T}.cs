namespace Light.Easy.Epos.Domain.Messaging
{
    public interface IEposWithOrderIdMessage<T>
    {
        T OrderId { get; set; }
    }
}