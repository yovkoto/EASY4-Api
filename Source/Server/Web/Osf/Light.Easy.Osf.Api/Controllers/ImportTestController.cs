namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Shared.Controllers;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using OfficeOpenXml;
    using System.IO;
    using System.Threading.Tasks;

    [Route("[controller]")]

    public class ImportTestController : ApiController
    {
        public ImportTestController()
        {
            
        }

        [HttpPost]
        public async Task<IActionResult> CheckExcelNuGetOnLinux([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File not selected or empty");
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var stream = file.OpenReadStream())
            using (var package = new ExcelPackage(stream))
            {
                var worksheet = package.Workbook.Worksheets[0];

                var cellValue = worksheet.Cells["A2"].Text;

                return Ok(cellValue);
            }
        }

    }
}
