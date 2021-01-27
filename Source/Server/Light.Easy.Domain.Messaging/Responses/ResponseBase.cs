namespace Light.Easy.Domain.Messaging.Responses
{
    public interface ResponseBase : MessageBase
    {
        object Data { get; }
    }
}
