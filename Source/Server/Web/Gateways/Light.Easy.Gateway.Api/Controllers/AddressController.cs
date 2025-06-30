namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Security;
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
        private static readonly RequestTimeout RequestTimeOut = RequestTimeout.After(s: 69);

        private readonly IBus bus;

        public AddressController(IBus bus)
        {
            this.bus = bus;
        }

        [HttpPost("[action]")]
        public async Task<ValidateAddressesResponse> Validate(OperationContextTyped<ValidateAddressesRequest> request)
        {
            request.Unwrap();

            var model = request.GetModel();

            var client = this.bus.CreateRequestClient<ValidateAddressesRequest>();

            using var req = client.Create(
                new ValidateAddressesRequest
                {
                    ApiKey = model.ApiKey,

                    Addresses = model.Addresses,

                    Firstname = model.Firstname,
                    Surname = model.Surname,
                    AcademicTitle = model.AcademicTitle,
                    BirthDate = model.BirthDate,
                    Gender = model.Gender,

                    Market = model.Market,
                    RetailerId = model.RetailerId,
                    TariffIdentifier = model.TariffIdentifier,
                    Type = model.Type
                },
                timeout: RequestTimeOut);

            var response = await req.GetResponse<ValidateAddressesResponse>();

            return response.Message;
        }
    }
}
