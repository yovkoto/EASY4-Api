namespace Light.Easy.Ds.Domain.Messages
{
    using MassTransit;
    using System.Collections.Generic;

    public interface IDownloadSignedPdfResponse
    {
        MessageData<byte[]> Data { get; }

        string ContentType { get; }

        string Name { get; }

        IDictionary<string, string> Tags { get; }
    }
}
