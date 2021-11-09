namespace Light.Easy.Osf.Api.Controllers
{
    using GreenPipes.Caching;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.Domain.PcatEx;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Threading.Tasks;

    [Route("api/[controller]")]
    [ApiController]
    public class PcatProcessController : ApiController
    {
        private readonly ICache cache;
        private readonly ILogger<PcatProcessController> logger;
        //private readonly IOrderService orderService;
        //private readonly IContractSummaryService contractSummaryService;

        public PcatProcessController(
            //ILigService ligService,
            //IOrderService orderService,
            ICache cache,
            //IContractSummaryService contractSummaryService,
            ILogger<PcatProcessController> logger)
        {
            //this.ligService = ligService ?? throw new ArgumentNullException(nameof(ligService));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
            //this.orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
            this.cache = cache;
            //this.contractSummaryService = contractSummaryService;
        }


        //[HttpPost("[action]")]
        //public async Task<IActionResult> Process([FromQuery] PcatExVersionRequestModel model)
        ////{
        ////    var resp = await this.service.Process(model, PathSeparator + GetCatalogUrl.ToLower());
        ////    //    if (version.Ok)
        ////    //    {
        ////    //        if(version.Data as context.Model)
        ////    //        res = await this.service.GetCatalog(model, PathSeparator + GetCatalogUrl.ToLower());
        ////    //    }
        // return Ok();
       // }
    }
}
