namespace Light.Easy.Web.IO.Api.Controllers
{
    using Easy.Domain.Shared.Interfaces;
    using Easy.Domain.Shared.Models.Pdfs;
    using Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]/[action]")]
    public class PDFController(IPDFService pdfService) : EasyBaseController
    {
        public IActionResult CheckStringInPdf([FromForm] PdfCheckRequest request)
        {
            if (string.IsNullOrEmpty(request.File))
            {
                return BadRequest("No file uploaded.");
            }

            var containsString = pdfService.DoesPdfContainsString(request);
            return Ok(new { containsString.ContainsStrings, containsString.DoesPdfContainsAllStrings });
        }
    }
}
