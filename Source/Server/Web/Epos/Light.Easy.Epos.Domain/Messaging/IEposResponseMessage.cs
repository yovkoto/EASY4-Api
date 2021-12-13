namespace Light.Easy.Epos.Domain.Messaging
{
    using System.IO;

    public interface IEposResponseMessage : IBigXmlMessage<Stream>, IEposWithCorrelationIdMessage<System.Guid>
    {
        bool IsFirst { get; set; }

        bool IsOkey { get; set; }

        bool IsPdf { get; set; }
    }
}
