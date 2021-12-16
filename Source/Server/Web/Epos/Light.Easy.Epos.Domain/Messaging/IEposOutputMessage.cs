namespace Light.Easy.Epos.Domain.Messaging
{
    using System;
    using System.IO;

    public interface IEposOutputMessage : IEposWithCorrelationIdMessage<Guid>, IBigXmlMessage<Stream>
    {
        bool IsPdf { get; set; }

        bool HasError { get; set; }

        string OrderId { get; set; }

        string FileName { get; set; }
    }
}
