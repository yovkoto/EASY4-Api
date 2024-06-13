namespace Light.Easy.Web.IO.Domain.Models
{
    using Microsoft.AspNetCore.Http;
    using System.Collections.Generic;

    public class PdfCheckRequest
    {
        public string BrandToValidate { get; set; }
        
        /// <summary>
        /// Represents the file and will be passed as base64 format
        /// </summary>
        public string File { get; set; }

        public ICollection<string> SearchStrings { get; set; } = new List<string>();
    }
}
