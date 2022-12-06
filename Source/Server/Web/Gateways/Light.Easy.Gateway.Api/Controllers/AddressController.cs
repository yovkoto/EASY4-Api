namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Gateway.Api.Messaging.Messages;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly IBus bus;

        public AddressController(IBus bus)
        {
            this.bus = bus;
        }

        [HttpPost("[action]")]
        public async Task<IValidateAddressesResponse> Validate(OperationContextTyped<ValidateAddressRequest> request)
        {
            request.Unwrap();

            var client = this.bus.CreateRequestClient<IValidateAddressesRequest>();

            using var req = client.Create(new
            {
                Addresses = request.model.Address,
                request.model.ApiKey
            });

            var response = await req.GetResponse<IValidateAddressesResponse>();

            return response.Message;
        }
    }
}
