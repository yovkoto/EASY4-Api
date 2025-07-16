namespace Light.Easy.Core.Storage.Azure.Domain
{
    public class BlobStorageSettings
    {
        public string AccountName { get; set; }

        public string SasToken { get; set; }
    }

    public class BlobLockedStorageSettings : BlobStorageSettings { }
}
