namespace Light.Easy.Web.IO.Api.Controllers
{
    using Domain.Models;
    using Domain.PDF;
    using Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]/[action]")]
    public class PDFController(IPDFService pdfService) : EasyBaseController
    {
        public IActionResult CheckStringInPdf([FromForm] PdfCheckRequest request)
        {
            if (request.File == null || request.File.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            if (request.SearchStrings.Count is 0)
            {
                return BadRequest("No search criteria");
            }

            var containsString = pdfService.DoesPdfContainsString(request, request.SearchStrings);
            return Ok(new { containsString.ContainsStrings, containsString.DoesPdfContainsAllStrings });
        }
    }
}
