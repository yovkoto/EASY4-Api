#if DEBUG
namespace Light.Easy.Dsl.Web.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Dsl.Domain.Dtos.Requests;
    using Light.Easy.Dsl.Domain.Dtos.Responses;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous] // TODO Remove
    [ApiController]
    [Route("[controller]")]
    // [Authorize(Policy = Policies.Authenticated)]
    public class TestController : ControllerBase
    {
        private readonly IBus bus;

        public TestController(IBus bus)
        {
            this.bus = bus;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> CustomerLogin(OperationContextTyped<LoginCustomerRequestDto> request)
        {
            var requestClient = this.bus.CreateRequestClient<OperationContextTyped<LoginCustomerRequestDto>>();
            var response = await requestClient.GetResponse<ProcessDTO>(request, default, RequestTimeout.None);
            return this.Ok(response.Message);
        }
    }
}
#endif