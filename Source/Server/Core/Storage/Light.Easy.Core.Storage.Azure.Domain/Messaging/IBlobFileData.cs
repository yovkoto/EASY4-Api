namespace Light.Easy.Core.Storage.Azure.Domain.Messaging
{
    using System.Collections.Generic;
    using MassTransit;

    public interface IBlobFileData
    {
        MessageData<byte[]> Data { get; }

        string ContentType { get; }

        string Name { get; }

        IDictionary<string, string> Tags { get; }
    }

    public interface IBlobList
    { 
        IEnumerable<IBlobFileData> Data { get; }
    }
}
