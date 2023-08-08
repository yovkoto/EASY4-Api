namespace Light.Easy.Web.EPM.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.Domain;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]")]
    [AllowAnonymous]
    public class SupportController : ReadController<Product, string>
    {
        private readonly IProductService productService;
        private readonly IHardwareService hardwareService;
        private readonly IOptionService optionService;

        public SupportController(
            IProductService productService,
            IHardwareService hardwareService,
            IOptionService optionService)
            : base(productService)
        {
            this.productService = productService;
            this.hardwareService = hardwareService;
            this.optionService = optionService;
        }

        [HttpGet("[action]")]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> GetCmExport()
        {
            return await EasyWrapper<GetCmSupport>.RunAutoAsync<GetCmSupport, object>(
                async () =>
            {
                return await this.productService.GetCmExport();
            }, null, null);
        }
    }
}
