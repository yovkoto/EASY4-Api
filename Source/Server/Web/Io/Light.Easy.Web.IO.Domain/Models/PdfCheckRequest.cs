namespace Light.Easy.Web.IO.Domain.Models
{
    using Microsoft.AspNetCore.Http;

    public class PdfCheckRequest
    {
        public IFormFile File { get; set; }
        public string SearchString { get; set; }
    }
}
