namespace Light.Easy.Web.IO.Api.Controllers
{
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.Models.Pdfs;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]")]
    public class PDFController(IPDFService pdfService) : EasyBaseController
    {
        [HttpPost("[action]")]
        public IActionResult CheckStringInPdf([FromForm] PdfCheckRequest request)
        {
            if (string.IsNullOrEmpty(request.File))
            {
                return this.BadRequest("No file uploaded.");
            }

            var containsString = pdfService.DoesPdfContainsString(request);
            return this.Ok(new { containsString.ContainsStrings, containsString.DoesPdfContainsAllStrings });
        }
    }
}
