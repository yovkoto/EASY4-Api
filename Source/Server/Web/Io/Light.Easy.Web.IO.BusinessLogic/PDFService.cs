namespace Light.Easy.Web.IO.BusinessLogic
{
    using Light.Easy.Web.IO.Domain.PDF;
    using System.IO;
    using System;
    using UglyToad.PdfPig;
    using Light.Easy.Web.IO.Domain.Models;
    using System.Linq;

    public class PDFService: IPDFService
    {
        public bool DoesPdfContainsString(PdfCheckRequest request, string input)
        {
            using var pdfStream = new MemoryStream();
            request.File.CopyTo(pdfStream);

            pdfStream.Position = 0;

            using var document = PdfDocument.Open(pdfStream);
            var text = string.Join(" ", document.GetPages().Select(page => page.Text));

            var containsString = text.Contains(input, StringComparison.OrdinalIgnoreCase);
            return containsString;
        }
    }
}
