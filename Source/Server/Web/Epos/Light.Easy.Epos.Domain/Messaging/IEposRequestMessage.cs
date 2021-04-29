namespace Light.Easy.Epos.Domain.Messaging
{
    public interface IEposRequestMessage<T> : IEposBaseRequestMessage<T>, IEposWithOrderIdMessage<string>
    {
    }
}
