namespace Light.Easy.Web.IO.Domain.PDF
{
    using Models;
    using System.Collections.Generic;

    public interface IPDFService
    {
        PDFCheckResponse DoesPdfContainsString(PdfCheckRequest request, IEnumerable<string> inputs);
    }
}
