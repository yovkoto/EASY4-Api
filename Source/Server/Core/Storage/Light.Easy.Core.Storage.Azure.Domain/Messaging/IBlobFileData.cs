namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    using MassTransit;

    public interface IBlobFileData
    {
        MessageData<byte[]> Data { get; }

        string ContentType { get; }
    }
}
