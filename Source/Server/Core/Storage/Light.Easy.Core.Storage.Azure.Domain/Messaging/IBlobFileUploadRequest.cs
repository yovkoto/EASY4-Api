namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    using Light.Easy.Domain.Common.Log;
    using MassTransit;
    using System.Collections.Generic;

    public interface IBlobFileUploadRequest : IBlobFileData, IBlobFileRequest
    {
        EStorageDocumentType StorageDocumentType { get; set; }
    }

    public class BlobFileUploadRequest : BlobFileUploadDto, IBlobFileUploadRequest
    {
        public MessageData<byte[]> Data { get; set; }
    }

    public class BlobFileUploadDto : IBlobFileUploadRequest
    {
        public MessageData<byte[]> Data { get; set; }

        public byte[] DataX { get; set; }

        public string ContentType { get; set; }

        public string Name { get; set; }

        public IDictionary<string, string> Tags { get; set; }

        public bool RequiresLockedStorage { get; set; }

        public bool IsArchive { get; set; }

        public string BlobName { get; set; }

        public string ContainerName { get; set; }

        public LogContextBase LogContext { get; set; }

        public EStorageDocumentType StorageDocumentType { get; set; }
    }

    public enum EStorageDocumentType
    {
        Blob,
        Share

    }
}
