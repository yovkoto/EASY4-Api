namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    using System.Collections.Generic;
    using MassTransit;

    public record BlobFileUploadRequestRecord : IBlobFileUploadRequest
    {
        public MessageData<byte[]> Data { get; init; }

        public string ContentType { get; init; }

        public string Name { get; init; }

        public IDictionary<string, string> Tags { get; init; }

        public bool RequiresLockedStorage { get; init; }

        public string BlobName { get; init; }

        public string ContainerName { get; init; }
    }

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
    }
}
