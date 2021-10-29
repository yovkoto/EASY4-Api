namespace Light.Easy.Cable.Web.Controllers
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;


    [Route("[controller]")]
    public class LegacyController : ApiController
    {
        private readonly ICableService cableService;

        public LegacyController(ICableService cableService)
        {
            this.cableService = cableService;
        }

        [HttpGet("[action]")] ///legacy/serviceaddresses
        public ActionResult ServiceAddresses([FromQuery] Light.Easy.Cable.Domain.Model.Address model)
        {
            var res = this.cableService.GetAddress(new OperationContext()
            {
                Model = model
            });

            if (res == null)
            {
                return BadRequest(); // Here is one return type
            }
            if (res.Error?.ApiError != null)
            {
                return StatusCode((int)res.Error.HttpStatus, res.Error.ApiError);
            }
            return Ok(res.serviceAddresses);
        }

        [HttpGet("[action]")] ///legacy/portfolio
        public ActionResult Portfolio()
        {
            var res = this.cableService.GetPortfolio(new OperationContext());

            if (res == null)
            {
                return BadRequest(); // Here is one return type
            }
            if (res.Error?.ApiError != null)
            {
                return StatusCode((int)res.Error.HttpStatus, res.Error.ApiError);
            }
            return Ok(res.portfolio.cable);

        }

        [HttpGet("[action]")] ///legacy/marketability
        public object Marketability([FromQuery] Address model)
        {
            var res = this.cableService.GetMarketability(new OperationContext()
            {
                Model = model
            });

            if (res == null)
            {
                return BadRequest(); // Here is one return type
            }
            if (res.Error?.ApiError != null)
            {
                return StatusCode((int)res.Error.HttpStatus, res.Error.ApiError);
            }
            return Ok(res);
        }

        //
        //[HttpGet("[action]")] ///legacy/attachments
        //public object Attachments([FromQuery] Attachment model)
        //{
        //    return this.cableService.GetAttachments(new OperationContext()
        //    {
        //        Model = model
        //    });

        //}
    }
}
