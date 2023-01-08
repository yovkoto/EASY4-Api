namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Gateway.Domain.Address.Messages;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    [Authorize]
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
                ApiKey = request.model.ApiKey,

                Addresses = request.model.Addresses,

                Firstname = request.model.Firstname,
                Surname = request.model.Surname,
                AcademicTitle = request.model.AcademicTitle,
                BirthDate = request.model.BirthDate,
                Gender = request.model.Gender,

                Market = request.model.Market,
                RetailerId = request.model.RetailerId,
                TariffIdentifier = request.model.TariffIdentifier,
                Type = request.model.Type
            });

            var response = await req.GetResponse<ValidateAddressesResponse>();

            return response.Message;
        }
    }
}
