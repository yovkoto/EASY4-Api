using System.IO;

namespace Light.Easy.Core.Storage.Azure.Domain
{
    public interface BlobFile
    {
        string ContainerName { get; }

        Stream Stream { get; }

        string BlobName { get; }

        string ContentType { get; }
    }
}
