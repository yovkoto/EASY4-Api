namespace Light.Easy.Core.Storage.Azure.Domain
{
    using System.IO;

    public class BaseBlobResponse
    {
        public BaseBlobResponse(byte[] data, string contentType)
        {
            this.Data = data;
            this.ContentType = contentType;
        }

        public byte[] Data { get; set; }

        public string ContentType { get; set; }
    }
}
