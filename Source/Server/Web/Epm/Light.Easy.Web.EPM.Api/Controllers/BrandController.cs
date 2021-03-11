namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Web.EPM.BusinessLogic;

    public class BrandController : ReadController<Brand, int>
    {
        private readonly ILogger<BrandController> logger;

        private readonly IBrandService brandService;

        public BrandController(
            IBrandService brandService,
            ILogger<BrandController> logger) : base(brandService)
        {
            this.logger = logger;
            this.brandService = brandService;
        }

        [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<BrandDTO>>> List()
        {
            return this.Ok((await this.brandService.All()).To<BrandDTO>());
        }

        [HttpGet("single/{brand}")]
        public async Task<ActionResult<BrandDTO>> GetSingle(string brand)
        {
            Console.WriteLine("epm get:" + brand);
            return await EasyWrapper<BrandDTO>.RunAutoAsync<BrandDTO, object>(() =>
            {
                return this.brandService.GetByKey(brand).Result.ToDTO();
            },
            null, null);
            //return this.Ok((await this.brandService.GetByKey(brand)).ToDTO());
        }
    }
}
