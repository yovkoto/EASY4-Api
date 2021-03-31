namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using Serilog;
    using System.Threading.Tasks;

    [ApiController]
    [Route("{controller}")]
    public class CancellationController : WebStoreController
    {
        IBrandContainerService brandService;
        //ICustomerService customerService;

        public CancellationController(IBrandContainerService brandService)
        {
            this.brandService = brandService;
        }
    }
}
