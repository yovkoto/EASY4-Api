namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Shop.Abstractions;
    using Light.Easy.Shop.Domain.DTO;
    using Light.Easy.Shop.Domain.Enums;
    using Light.Easy.Shop.Domain.Filter;
    using Light.Easy.Shop.Domain.RequestModels;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [Route("[controller]/order")]
    [Authorize(Policy = Policies.Authenticated)]
    public class ShopController : EasyBaseController
    {
        private readonly ILogger<ShopController> logger;
        private readonly IOrderService orderService;
        private readonly IProductService productService;


        public ShopController(ILogger<ShopController> logger,
            IOrderService orderService,
            IProductService productService)
        {
            this.logger = logger;
            this.orderService = orderService;
            this.productService = productService;
        }

        [HttpGet("~/[controller]/products")]
        [AuthorizeRoles(Roles.ProductOrder, Roles.ShopManager, Roles.PortalAdministrator)]
        public async Task<IActionResult> GetProducts()
        {
            return await EasyWrapper<EasyList<Shop.Domain.DTO.ShopProductDTO>>.RunAutoAsync<EasyList<Shop.Domain.DTO.ShopProductDTO>, object>(async () =>
            {
                var products = await this.productService.Get();
                return new EasyList<Shop.Domain.DTO.ShopProductDTO>
                {
                    Data = products
                };
            },
            null, null);
        }

        [HttpGet("{id}")]
        [AuthorizeRoles(Roles.ProductOrder, Roles.ShopManager, Roles.PortalAdministrator, Roles.Positions.Hl, Roles.Positions.Bo)]
        public async Task<IActionResult> GetOrder(int id)
        {
            return await EasyWrapper<ShopOrderDTO>.RunAutoAsync<ShopOrderDTO, object>(async () =>
            {
                return await this.orderService.GetByKey(id);
            },
            null, null);
        }

        [HttpGet("list")]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> GetOrders()
        {
            return await EasyWrapper<EasyList<ShopOrderDTO>>.RunAutoAsync<EasyList<ShopOrderDTO>, object>(async () =>
            {
                var orders = await this.orderService.Get();

                return new EasyList<ShopOrderDTO>
                {
                    Data = orders
                };
            },
            null, null);
        }

        [HttpGet("{_void}/list")]
        [AuthorizeRoles(Roles.ProductOrder, Roles.ShopManager, Roles.PortalAdministrator)]
        public async Task<IActionResult> GetVoidOrders(string _void)
        {
            return await EasyWrapper<EasyList<ShopOrderDTO>>.RunAutoAsync<EasyList<ShopOrderDTO>, object>(async () =>
            {
                var orders = await this.orderService.GetByVoid(_void);
                return new EasyList<ShopOrderDTO>
                {
                    Data = orders
                };
            },
            null, null);
        }

        [HttpPost("add")]
        [AuthorizeRoles(Roles.ProductOrder, Roles.ShopManager)]
        public async Task<IActionResult> AddOrder([FromBody] ShopOrderDTO model)
        {
            return await EasyWrapper<ShopOrderDTO>.RunAutoAsync<ShopOrderDTO, object>(async () =>
            {
                return await this.orderService.Add(model);
            },
            null, null);
        }

        [HttpPost("filter")]
        [AuthorizeRoles(Roles.Positions.Hl, Roles.PortalAdministrator, Roles.Positions.Bo)]
        public async Task<IActionResult> FilterOrders(OrderFilterCriteria model)
        {
            return await EasyWrapper<OrderFilterResponse>.RunAutoAsync<OrderFilterResponse, object>(async () =>
            {
                return await this.orderService.Filter(this.User, model);
            },
            null, null);
        }

        [HttpPatch("{id}/status")]
        [AuthorizeRoles(Roles.Positions.Hl, Roles.Positions.Bo, Roles.PortalAdministrator)]
        public async Task<IActionResult> ChangeOrderStatus(int id, [FromBody] ChangeOrderStatusRequest model)
        {
            return await EasyWrapper<ShopOrderDTO>.RunAutoAsync<ShopOrderDTO, object>(async () =>
            {
                return await this.orderService.ChangeOrderStatus(id, model);
            },
            null, null);
        }
    }
}
