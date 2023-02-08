namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Attributes;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Security;
    using Light.Easy.Shop.BusinessLogic;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;

    [Route("[controller]/order")]
    public class ShopController : EasyBaseController
    {
        [HttpGet("~/[controller]/products")]
        [AuthorizeRoles(Roles.ProductOrder, Roles.ShopManager)]
        public async Task<IActionResult> GetProducts()
        {
            throw new NotImplementedException();
        }

        [HttpGet("list")]
        [Security(SecurityRuleIp.Rules.Local, ESecurityType.valdiateIp)]
        public async Task<IActionResult> GetOrders()
        {
            throw new NotImplementedException();
        }

        [HttpGet("{_void}/list")]
        [AuthorizeRoles(Roles.ProductOrder, Roles.ShopManager)]
        public async Task<IActionResult> GetVoidOrders(string _void)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        [AuthorizeRoles(Roles.ProductOrder, Roles.ShopManager)]
        public async Task<IActionResult> AddOrder()
        {
            throw new NotImplementedException();
        }

        [HttpPatch("status")]
        [AuthorizeRoles(Roles.BackOffice)]
        public async Task<IActionResult> ChangeOrderStatus()
        {
            throw new NotImplementedException();
        }
    }
}
