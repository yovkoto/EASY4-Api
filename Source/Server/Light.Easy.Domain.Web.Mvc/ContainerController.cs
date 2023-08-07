namespace Light.Easy.Domain.Web.Mvc.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Models.Info;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]")]
    [AuthorizeRoles(Roles.PortalAdministrator)]
    public class ContainerController : EasyBaseController
    {
        [HttpGet("[action]")]
        public IActionResult Version()
        {
            return this.Ok(ContainerInfo.Get());
        }

        [HttpGet("[action]")]
        [AllowAnonymous]
        public IActionResult Ip()
        {
            // Dictionary<string, string> requestHeaders = new Dictionary<string, string>();
            // foreach (var header in Request.Headers)
            // {
            //     requestHeaders.Add(header.Key, header.Value);
            // }
            /*
            "Cookie": "visid_incap_2737258=tsHM986zQluHATOGxISAZhbZ22MAAAAAQUIPAAAAAAAym14sEIv2AiZcP2t4m0tq; visid_incap_2737260=pa9JW6URRpmhs9ktCsbXURfZ22MAAAAAQUIPAAAAAAAQ0g98jAIDWiFpS1OWSECA",
            "Host": "osf.tradelight.net",
            "User-Agent": "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/111.0.0.0 Safari/537.36",
            "X-Request-ID": "b3db3e2f13503ea050ff7495052a57a2",
            "X-Real-IP": "78.90.78.7",
            "X-Forwarded-For": "78.90.78.7",
            "X-Forwarded-Host": "osf.tradelight.net",
            "X-Forwarded-Port": "443",
            "X-Forwarded-Proto": "https",
            "X-Forwarded-Scheme": "https",
            "X-Scheme": "https",
            */

            string yourIp = string.Empty;
            if (!string.IsNullOrEmpty(this.Request.Headers["X-Forwarded-For"]))
            {
                yourIp = this.Request.Headers["X-Forwarded-For"];
            }
            else
            {
                yourIp = this.HttpContext.Connection.RemoteIpAddress.IpToString();
            }

            return this.Ok(new { yourIp });
        }

        [HttpGet("[action]")]
        public IActionResult Context()
        {
            return this.Ok(ContainerContext.Current);
        }

        [HttpPost("[action]")]
        public IActionResult Proxy(ProxyModel model)
        {
            return this.Ok(NetHelper.Run(model.GetRequest(this.HttpContext)));
        }
    }
}
