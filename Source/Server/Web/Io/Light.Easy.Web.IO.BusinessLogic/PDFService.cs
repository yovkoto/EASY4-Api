namespace Light.Easy.Web.IO.BusinessLogic
{
    using Domain.Models;
    using Domain.PDF;
    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using UglyToad.PdfPig;

    public class PDFService(IOptions<ValidatePdfCriteria> criteriaSettings) : IPDFService
    {
        private readonly ValidatePdfCriteria criteriaSettings = criteriaSettings.Value;

        public PDFCheckResponse DoesPdfContainsString(PdfCheckRequest request)
        {
            byte[] pdfBytes = Convert.FromBase64String(request.File);

            using var pdfStream = new MemoryStream(pdfBytes);
            pdfStream.Position = 0;

            using var document = PdfDocument.Open(pdfStream);
            var text = string.Join(" ", document.GetPages().Select(page => page.Text));

            List<ContainsString> containsStrings = [];
            var brandToValidate = criteriaSettings.Criteria.First(x => string.Equals(x.BrandKey, request.BrandToValidate, StringComparison.CurrentCultureIgnoreCase));

            foreach (var criteria in brandToValidate.SearchCriteria)
            {
                var containsString = text.Contains(criteria, StringComparison.OrdinalIgnoreCase);
                containsStrings.Add(new ContainsString(criteria, containsString));
            }

            foreach (var stringToSearch in request.SearchStrings)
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
