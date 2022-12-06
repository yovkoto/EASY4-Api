namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    
    using Light.Easy.Gateway.Domain.Address.Messages;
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
        public async Task<ValidateAddressesResponse> Validate(OperationContextTyped<ValidateAddressesRequest> request)
        {
            request.Unwrap();

            var client = this.bus.CreateRequestClient<ValidateAddressesRequest>();

            using var req = client.Create(new ValidateAddressesRequest
            {
                Addresses = request.model.Addresses,
                ApiKey = request.model.ApiKey
            });

            var response = await req.GetResponse<ValidateAddressesResponse>();

            return response.Message;
        }
    }
}
