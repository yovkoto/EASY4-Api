namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using System.Collections.Generic;

    public interface IOrderStartResponseMessage
    {
        List<byte[]> Pdfs { get; set; }

        List<string> PdfFileNames { get; set; }

        string Error { get; }
    }
}
