namespace Light.Easy.Epos.Domain.Messaging
{
    using System.IO;

    public interface IEposResponseMessage : IBigXmlMessage<Stream>, IEposWithOrderIdMessage<string>
    {
        bool IsFirst { get; set; }

        bool IsOkey { get; set; }

        bool IsPdf { get; set; }
    }
}
