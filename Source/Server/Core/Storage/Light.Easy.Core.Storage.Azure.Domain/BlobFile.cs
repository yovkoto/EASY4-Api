namespace Light.Easy.Core.Storage.Azure.Domain
{
    public interface IBlobFile
    {
        string ContainerName { get; }

        byte[] Bytes { get; }

        string BlobName { get; }

        string ContentType { get; }
    }
}
