namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    public interface IBlobIdentifier : IBlobContainer
    {
        string BlobName { get; }
    }

    public interface IBlobContainer
    {
        string ContainerName { get; }
    }
}