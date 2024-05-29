namespace Light.Easy.Web.IO.Domain.Models
{
    using System.Collections.Generic;

    public class PDFCheckResponse
    {
        public ICollection<ContainsString> ContainsStrings { get; init; }

        public bool DoesPdfContainsAllStrings { get; init; }

    }

    public struct ContainsString(string stringToSearch, bool doesPdfContains)
    {
        public string StringToSearch = stringToSearch;
        public readonly bool DoesPdfContains = doesPdfContains;
    }
}
