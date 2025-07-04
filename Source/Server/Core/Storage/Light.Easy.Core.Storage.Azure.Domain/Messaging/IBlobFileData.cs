namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    using MassTransit;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Log;
    using MassTransit;

    public interface IBlobFileData
    {
        MessageData<byte[]> Data { get; }

        string ContentType { get; }

        string Name { get; }

        IDictionary<string, string> Tags { get; }

        LogContextBase LogContext { get; }
    }

    public interface IBlobList
    {
        IEnumerable<IBlobFileData> Data { get; }
    }
}
