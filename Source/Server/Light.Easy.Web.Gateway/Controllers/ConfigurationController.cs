//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace Light.Easy.Web.Gateway.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ConfigurationController : ControllerBase
//    {
//        public async Task<ActionResult<IEnumerable<BrandDTO>>> Get()
//        {
//            return this.Ok(this.Mapper.ProjectTo<BrandDTO>(await this.brandService.All()).ToList());
//        }
//    }
//}