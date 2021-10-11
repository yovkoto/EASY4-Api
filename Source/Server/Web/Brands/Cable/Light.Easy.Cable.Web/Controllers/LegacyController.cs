namespace Light.Easy.Cable.Web.Controllers
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    [Route("[controller]")]
    public class LegacyController : ApiController
    {
        private readonly ICableService cableService;

        public LegacyController(ICableService cableService)
        {
            this.cableService = cableService;
        }

        [HttpGet("[action]")] ///legacy/serviceaddresses
        public async Task<IActionResult> ServiceAddresses([FromQuery] Light.Easy.Cable.Domain.Model.Address model)
        {
            return await EasyWrapper<ServiceAddresses>.RunAuto<ServiceAddresses, object>(() =>
            {
                return this.cableService.GetAddress(OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                    try
                    {
                        c.Model = model;
                    }
                    catch (Exception ex)
                    {
                        throw new EasyException(ErrorCodes.Container.Cable.CableMissingAddress, ex);
                    }
                })).GetAwaiter().GetResult();
            },
            null, null);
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
    }
}
