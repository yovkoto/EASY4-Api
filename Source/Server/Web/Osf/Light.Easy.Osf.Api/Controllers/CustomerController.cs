using Light.Easy.Domain.Security;
using Light.Easy.Domain.Shared.Controllers;
using Light.Easy.Domain.Shared.Utils;
using Light.Easy.Models.DTO.Booking;
using Light.Easy.Osf.BusinessLogic.Abstractions;
using Light.Easy.Osf.Domain.Customer;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Light.Easy.Domain.Common.Constants;

namespace Light.Easy.Osf.Api.Controllers
{
    public class CustomerController : ApiController
    {
        IOsfCustomerService customerService;

        public CustomerController(IOsfCustomerService customerService)
        {
            this.customerService = customerService;
        }

        [HttpPost]
        [Route("[action]/{brand}")]
        public async Task<IActionResult> Load(string brand, OperationContextTyped<CustomerDTO> context)
        {
            context.Principal = EasyPrincipal.FromContext(HttpContext);

            return Ok(await this.customerService.Load(brand, context.Unwrap(HttpContext)));
        }
    }
}
