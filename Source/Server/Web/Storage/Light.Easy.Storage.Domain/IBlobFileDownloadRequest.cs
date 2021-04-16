namespace Light.Easy.Storage.Domain
{
    public interface IBlobFileDownloadRequest
    {
        string ContainerName { get; }

        string FileName { get; }
    }
}
