namespace Light.Easy.Core.Storage.Azure.Domain
{
    public interface BlobFile
    {
        string ContainerName { get; }

        byte[] Bytes { get; }

        string BlobName { get; }

        string ContentType { get; }
    }
}
