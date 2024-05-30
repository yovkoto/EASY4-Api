namespace Light.Easy.Web.IO.Domain.Models
{
    using Microsoft.AspNetCore.Http;
    using System.Collections.Generic;

    public class PdfCheckRequest
    {
        public IFormFile File { get; set; }
        public ICollection<string> SearchStrings { get; set; }
    }
}
