namespace Light.Easy.Domain.Messaging.Responses
{
    using Light.Easy.Domain.Messaging.State;

    public interface IResponseBase
    {
        object Data { get; }
    }
}
