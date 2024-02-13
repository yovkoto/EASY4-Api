namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using OfficeOpenXml;
    using System.Linq;
    using System.Threading.Tasks;

    public class TippController : ApiController
    {
        private readonly ITippService tippService;

        public TippController(ITippService tippService)
        {
            this.tippService = tippService;
        }

        [HttpPost("[action]")]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> ImportTippExcelFile([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return this.BadRequest("File not selected or empty");
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var stream = file.OpenReadStream())
            using (var package = new ExcelPackage(stream))
            {
                var worksheet = package.Workbook.Worksheets[0];

                var cellValues = worksheet.Cells.Skip(13).ToList();
                var s = this.tippService.ImportTipp(cellValues);

                return this.Ok();
            }
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetTippData() => this.Ok(await this.tippService.GetTippData());

        [HttpGet("[action]/{cellcode}")]
        public async Task<IActionResult> GetTippCellcode(string cellcode)
        {
            var tipp = await this.tippService.GetTippCellcode(cellcode);

            if (tipp == null)
            {
                return this.BadRequest("No Tipp data with this Cellcode was found!");
            }

            return this.Ok(tipp);
        }
    }
}
