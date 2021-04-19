namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    public interface IBlobIdentifier
    {
        string BlobName { get; }

        string ContainerName { get; }
    }
}