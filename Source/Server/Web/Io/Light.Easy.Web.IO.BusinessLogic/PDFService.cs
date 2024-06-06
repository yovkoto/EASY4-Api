namespace Light.Easy.Web.IO.BusinessLogic
{
    using Domain.Models;
    using Domain.PDF;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using UglyToad.PdfPig;

    public class PDFService: IPDFService
    {
        public PDFCheckResponse DoesPdfContainsString(PdfCheckRequest request, IEnumerable<string> inputs)
        {
            using var pdfStream = new MemoryStream();
            request.File.CopyTo(pdfStream);

            pdfStream.Position = 0;

            using var document = PdfDocument.Open(pdfStream);
            var text = string.Join(" ", document.GetPages().Select(page => page.Text));

            List<ContainsString> containsStrings = [];

            foreach (var stringToSearch in inputs)
            {
                var containsString = text.Contains(stringToSearch, StringComparison.OrdinalIgnoreCase);
                containsStrings.Add(new ContainsString(stringToSearch, containsString));
            }

            return new PDFCheckResponse
            {
                ContainsStrings = containsStrings,
                DoesPdfContainsAllStrings = containsStrings.All(x => x.DoesPdfContains)
            };
        }
    }
}
