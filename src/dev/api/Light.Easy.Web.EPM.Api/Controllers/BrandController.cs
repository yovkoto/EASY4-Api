namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Store.BusinessLogic;
    using Light.Easy.Store.DataAccess.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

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
            //return this.Ok(this.Mapper.ProjectTo<BrandDTO>(await this.brandService.All().To<>).ToList());
            return this.Ok((await this.brandService.All()).To<BrandDTO>());
        }

        [HttpGet("single/{brand}")]
        public async Task<ActionResult<BrandDTO>> GetSingle(string brand)
        {
            var br = await this.brandService.GetByKey(brand);
            return this.Ok(br.ToDTO());
        }
    }
}
