namespace Light.Easy.Core.Storage.Azure.Domain
{
    public class BlobStorageSettings
    {
        public string BlobName { get; set; }

        public string BlobKey { get; set; }

        public string AccountName { get; set; }

        public string SasToken { get; set; }
    }

    public class BlobLockedStorageSettings : BlobStorageSettings { }

    public class BlobStorageArchiveSettings : BlobStorageSettings { }
}
