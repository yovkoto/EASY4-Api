namespace Light.Easy.Web.IO.Domain.PDF
{
    using Models;

    public interface IPDFService
    {
        PDFCheckResponse DoesPdfContainsString(PdfCheckRequest request);
    }
}
