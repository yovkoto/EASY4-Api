using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Light.Easy.Domain.Shared;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Shared.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Light.Easy.Domain.Web.Controllers
{
    //[Route("{controller}")]
    //[ApiController]
    //public class StoreController : ApiController
    //{
    //    [HttpGet("{action}")]
    //    public async Task<ActionResult<object>> Brand(string brand)
    //    {
    //        var container = ContainerContext.Current.Configuration.GetContainer(Constants.Containers.EPM);

    //        var res = NetHelper.Get(new NetRequest() { Url = NetPath.Combine(container.Url, "brand/single/" + ContainerContext.Current.Configuration.AppKey) });

    //        if (res.StatusCode == System.Net.HttpStatusCode.OK)
    //        {
    //            return this.Ok(res.Raw);
    //        }

    //        return BadRequest();
    //    }
    //}
}