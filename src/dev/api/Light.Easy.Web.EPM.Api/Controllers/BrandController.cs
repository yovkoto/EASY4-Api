using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Light.Easy.Core.Web.Mvc;
using Light.Easy.Models.DTO.Store;
using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Light.Easy.Store.BusinessLogic;

namespace Light.Easy.Web.EPM.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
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
            return this.Ok(this.Mapper.ProjectTo<BrandDTO>(await this.brandService.All()).ToList());
        }

        [HttpGet("single/{brand}")]
        public async Task<ActionResult<BrandDTO>> GetSingle(string brand)
        {
            
            var br = this.brandService.GetByKey(brand);
            return this.Ok(br.ToDTO());
        }
    }
}
