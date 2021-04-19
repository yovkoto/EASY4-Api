using MassTransit;

namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    public interface IBlobFileData
    {
        MessageData<byte[]> Data { get; }

        string ContentType { get; }
    }
}
