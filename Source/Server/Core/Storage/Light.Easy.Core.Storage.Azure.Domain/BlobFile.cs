namespace Light.Easy.Core.Storage.Azure.Domain
{
    public class BlobFile
    {
        public string ContainerName { get; set; }

        public byte[] Bytes { get; set; }

        public string BlobName { get; set; }

        public string ContentType { get; set; }
    }
}
