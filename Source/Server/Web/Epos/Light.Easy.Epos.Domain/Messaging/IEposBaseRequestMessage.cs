namespace Light.Easy.Epos.Domain.Messaging
{
    public interface IEposBaseRequestMessage<T> : IBigXmlMessage<T>
    {
        EposRequestSettings Settings { get; set; }
    }
}
