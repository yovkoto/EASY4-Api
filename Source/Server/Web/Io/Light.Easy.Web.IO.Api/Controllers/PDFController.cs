namespace Light.Easy.Web.IO.Api.Controllers
{
    using Domain.Models;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Light.Easy.Web.IO.Domain.PDF;

    [AllowAnonymous]
    [Route("[controller]/[action]")]
    public class PDFController(IPDFService pdfService) : EasyBaseController
    {
        public IActionResult CheckStringInPdf([FromForm] PdfCheckRequest request)
        {
            if (request.File == null || request.File.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            var containsString = pdfService.DoesPdfContainsString(request, request.SearchString);
            return Ok(new { ContainsString = containsString });
        }
    }
}
