using Light.Easy.Domain.Shared;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Shared.Utils;
using Light.Easy.Domain.Web.Controllers;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Light.Easy.Store.Web
{
    [Microsoft.AspNetCore.Mvc.Route("{controller}")]
    [ApiController]
    public class StoreController : ApiController
    {
        [HttpGet("{action}")]
        public async Task<ActionResult<object>> Brand(string brand)
        {
            var container = ContainerContext.Current.Configuration.GetContainer(Constants.Containers.EPM);

            var res = NetHelper.Get(new NetRequest() { Url = NetPath.Combine(container.Url, "brand/single/" + ContainerContext.Current.Configuration.AppKey) });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return this.Ok(res.Raw);
            }

            return BadRequest();
        }
    }
}
