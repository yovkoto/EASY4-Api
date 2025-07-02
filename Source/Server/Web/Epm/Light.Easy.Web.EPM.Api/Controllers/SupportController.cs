namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.Domain;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [AllowAnonymous]
    public class SupportController : ReadController<Product, string>
    {
        private readonly IProductService productService;

        public SupportController(
            IProductService productService)
            : base(productService)
        {
            this.productService = productService;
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
