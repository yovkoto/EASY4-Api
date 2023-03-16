namespace Light.Easy.Domain.Web.Mvc.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Shared.Models.Info;
    using Light.Easy.Domain.Web.Attributes;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc.Models;
    using System.Collections.Generic;

    [ApiController]
    [Route("[controller]")]
    [AuthorizeRoles(Roles.PortalAdministrator)]
    public class ContainerController : EasyBaseController
    {
        [HttpGet("[action]")]
        public IActionResult Version()
        {
            return Ok(ContainerInfo.Get());
        }

        [HttpGet("[action]")]
        [AllowAnonymous]
        public IActionResult Ip()
        {
            Dictionary<string, string> requestHeaders = new Dictionary<string, string>();
            foreach (var header in Request.Headers)
            {
                requestHeaders.Add(header.Key, header.Value);
            }

            return Ok(new { yourIp = HttpContext.Connection.RemoteIpAddress.IpToString(), requestHeaders });
        }

        [HttpGet("[action]")]
        public IActionResult Context()
        {
            return Ok(ContainerContext.Current);
        }

        [HttpPost("[action]")]
        public IActionResult Proxy(ProxyModel model)
        {
            return Ok(NetHelper.Run(model.GetRequest(HttpContext)));
        }
    }
}
