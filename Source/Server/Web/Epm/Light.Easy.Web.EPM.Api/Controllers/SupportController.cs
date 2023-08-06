namespace Light.Easy.Web.EPM.Api.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.EPM.Domain.Filter;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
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
