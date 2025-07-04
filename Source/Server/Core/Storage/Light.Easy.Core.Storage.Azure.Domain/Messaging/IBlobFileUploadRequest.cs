namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    using Light.Easy.Domain.Common.Log;
    using MassTransit;
    using System.Collections.Generic;

    public interface IBlobFileUploadRequest : IBlobFileData, IBlobFileRequest
    {
    }

    public class BlobFileUploadRequest : IBlobFileUploadRequest
    {
        public MessageData<byte[]> Data { get; set; }

        public string ContentType { get; set; }

        public string Name { get; set; }

        public IDictionary<string, string> Tags { get; set; }

        public bool RequiresLockedStorage { get; set; }

        public string BlobName { get; set; }

        public string ContainerName { get; set; }

        public LogContextBase LogContext { get; set; }
    }
}
