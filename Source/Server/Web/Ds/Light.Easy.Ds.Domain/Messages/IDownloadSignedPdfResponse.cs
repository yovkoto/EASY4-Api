namespace Light.Easy.Ds.Domain.Messages
{
    using System.Collections.Generic;
    using MassTransit;

    public interface IDownloadSignedPdfResponse
    {
        MessageData<byte[]> Data { get; }

        string ContentType { get; }

        string Name { get; }

        IDictionary<string, string> Tags { get; }
    }
}
