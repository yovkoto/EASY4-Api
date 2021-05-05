namespace Light.Easy.Epos.Domain.Messaging
{
    public interface IEposRequestMessage<T> : IBigXmlMessage<T>, IEposWithOrderIdMessage<string>
    {
    }
}
