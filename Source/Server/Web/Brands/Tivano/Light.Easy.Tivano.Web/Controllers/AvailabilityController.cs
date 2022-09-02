namespace Light.Easy.Tivano.Web.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Tivano.BusinessLogic;
    using Light.Easy.Tivano.Domain.Response;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using System.Xml;
    using static Light.Easy.Domain.Common.Constants;

    [ApiController]
    [Route("[controller]")]
    public class AvailabilityController : Controller
    {
        IBrandContainerService brandService;
       
        public AvailabilityController(IBrandContainerService brandService)
        {
            this.brandService = brandService;
        }


        [HttpPost("[action]")]
        public async Task<IActionResult> GetAvailability(OperationContextTyped<Easy.Domain.Shared.Models.Address> context)
        {
            return await EasyWrapper<AvailabilityResponseRaw>.RunAutoAsync<AvailabilityResponseRaw, object>(async () =>
            {
                return await ((TivanoBrandService)this.brandService).GetAvailabilityAsync(context.Unwrap(HttpContext));
            },
           null, null);
        }
    }
}
