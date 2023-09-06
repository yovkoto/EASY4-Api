namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Gateway.Domain.Address.Messages;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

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
                ApiKey = request.Model.ApiKey,

                Addresses = request.Model.Addresses,

                Firstname = request.Model.Firstname,
                Surname = request.Model.Surname,
                AcademicTitle = request.Model.AcademicTitle,
                BirthDate = request.Model.BirthDate,
                Gender = request.Model.Gender,

                Market = request.Model.Market,
                RetailerId = request.Model.RetailerId,
                TariffIdentifier = request.Model.TariffIdentifier,
                Type = request.Model.Type
            });

            var response = await req.GetResponse<ValidateAddressesResponse>();

            return response.Message;
        }
    }
}
