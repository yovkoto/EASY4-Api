namespace Light.Easy.Domain.Shared.Infrastructure
{
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.Models.Pdfs;
    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using UglyToad.PdfPig;

    public class PDFService(IOptions<ValidatePdfCriteria> criteriaSettings) : IPDFService
    {
        private readonly ValidatePdfCriteria criteriaSettings = criteriaSettings.Value;

        /// <summary>
        /// Check if the pdf contains the specified strings in the appsettings.json.
        /// </summary>
        /// <param name="request">The request will contain the brand to validate, the content of the file as base64 string and an optional collection of strings which you can pass to the function and validate the pdf with this criteria</param>
        /// <returns><see cref="PDFCheckResponse"/>.</returns>
        public PDFCheckResponse DoesPdfContainsString(PdfCheckRequest request)
        {
            // 2025-07-30 sm: disabled because of fibre pdf font problems
            return new PDFCheckResponse
            {
                ContainsStrings = request.SearchStrings.Select(x=> new ContainsString(x, true)).ToList(),
                DoesPdfContainsAllStrings = true
            };

            byte[] pdfBytes = Convert.FromBase64String(request.File);

            using var pdfStream = new MemoryStream(pdfBytes);

            pdfStream.Position = 0;

            using var document = PdfDocument.Open(pdfStream);

            var text = string.Join(" ", document.GetPages().Select(page => page.Text));

            List<ContainsString> containsStrings = [];

            var brandToValidate = this.criteriaSettings.Criteria.FirstOrDefault(x => string.Equals(x.BrandKey, request.BrandToValidate, StringComparison.CurrentCultureIgnoreCase));

            if (brandToValidate is not null)
            {
                // here we check if the brand is specified in the request and if it is we only check the criteria for that brand
                foreach (var criteria in brandToValidate.SearchCriteria)
                {
                    var containsString = text.Contains(criteria, StringComparison.OrdinalIgnoreCase);
                    containsStrings.Add(new ContainsString(criteria, containsString));
                }
            }
            else
            {
                // here we check all the criteria for all the brands
                this.criteriaSettings.Criteria.ForEach(criteria =>
                {
                    foreach (var stringToSearch in criteria.SearchCriteria)
                    {
                        var containsString = text.Contains(stringToSearch, StringComparison.OrdinalIgnoreCase);
                        containsStrings.Add(new ContainsString(stringToSearch, containsString));
                    }
                });
            }

            foreach (var stringToSearch in request.SearchStrings)
            {
                var containsString = text.Contains(stringToSearch, StringComparison.OrdinalIgnoreCase);
                containsStrings.Add(new ContainsString(stringToSearch, containsString));
            }

            return new PDFCheckResponse
            {
                ContainsStrings = containsStrings,
                DoesPdfContainsAllStrings = containsStrings.Any(x => x.DoesPdfContains)
            };
        }
    }
}
