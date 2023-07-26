namespace Light.Easy.Core.Storage.Azure.Domain
{
    using System.Collections.Generic;

    public class BaseBlobResponse
    {
        public BaseBlobResponse()
        {
        }

        public BaseBlobResponse(byte[] data, string contentType)
        {
            this.Data = data;
            this.ContentType = contentType;
        }

        public byte[] Data { get; set; }

        public string ContentType { get; set; }
    }

    public class BlobResponseWithTags : BaseBlobResponse
    {
        public string Name { get; set; }

        public IDictionary<string, string> Tags { get; set; }
    }
}