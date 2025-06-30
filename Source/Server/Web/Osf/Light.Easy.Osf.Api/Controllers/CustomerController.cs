namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    public class CustomerController : ApiController
    {
        private IOsfCustomerService customerService;

        public CustomerController(IOsfCustomerService customerService)
        {
            this.customerService = customerService;
        }

        [HttpPost]
        [Route("[action]/{brand}")]
        [AllowAnonymous]
        public async Task<IActionResult> Load(string brand, OperationContextTyped<CustomerDTO> context)
        {
            context.Principal = EasyPrincipal.FromContext(this.HttpContext);

            return this.Ok(await this.customerService.Load(brand, context.Unwrap(this.HttpContext)));
        }
    }
}
