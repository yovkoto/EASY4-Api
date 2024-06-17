namespace Light.Easy.Domain.Shared.Interfaces
{
    using Light.Easy.Domain.Shared.Models.Pdfs;

    public interface IPDFService
    {
        PDFCheckResponse DoesPdfContainsString(PdfCheckRequest request);
    }
}
