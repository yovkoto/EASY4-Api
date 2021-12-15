namespace Light.Easy.Epos.Domain.Messaging
{
    public interface IEposWithCorrelationIdMessage<T>
    {
        T CorrelationId { get; set; }
    }
}