using Light.Easy.Core.Storage.Azure.Domain;

namespace Light.Easy.Storage.Domain
{
    public interface IBlobFileDownloadResponse
    {
        BlobFile Data { get; }
    }
}
