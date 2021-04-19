namespace Light.Easy.Core.Storage.Azure.Domain
{
    using System.IO;

    public class BaseBlobResponse
    {
        public BaseBlobResponse(Stream data, string contentType)
        {

        }

        public Stream Data { get; set; }

        public string ContentType { get; set; }
    }
}
