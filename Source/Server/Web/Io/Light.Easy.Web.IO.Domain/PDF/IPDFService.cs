namespace Light.Easy.Web.IO.Domain.PDF
{
    using Models;

    public interface IPDFService
    {
        bool DoesPdfContainsString(PdfCheckRequest request, string input);
    }
}
