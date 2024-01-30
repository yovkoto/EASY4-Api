namespace Light.Easy.Osf.Api.Controllers
{
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using OfficeOpenXml;

    [Microsoft.AspNetCore.Components.Route("[controller]")]
    public class VVLController : ApiController
    {
        private readonly IVVLService vvlService;

        public VVLController(IVVLService vvlService)
        {
            this.vvlService = vvlService;
        }

        [HttpPost("[action]")]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> ImportVVLExcelFile([FromForm] IFormFile file)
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

                var cellValues = worksheet.Cells.Skip(6).ToList();
                var s = this.vvlService.ImportVVL(cellValues);

                return this.Ok();
            }
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetVVLData() => this.Ok(await this.vvlService.GetVVLData());
    }
}
