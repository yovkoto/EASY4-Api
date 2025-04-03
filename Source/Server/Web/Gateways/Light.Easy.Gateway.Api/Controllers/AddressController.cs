namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Gateway.Domain.Address.Messages;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class AddressController : ControllerBase
    {
        private readonly IBus bus;
        private readonly ILogger logger;

        public AddressController(IBus bus, ILogger logger)
        {
            this.bus = bus;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task<ValidateAddressesResponse> Validate(OperationContextTyped<ValidateAddressesRequest> request)
        {
            logger.LogInformation("Validate started");

            request.Unwrap();

            logger.LogInformation("Request unwrapped");

            var model = request.GetModel();

            logger.LogInformation("GetModel()");

            var client = this.bus.CreateRequestClient<ValidateAddressesRequest>();

            logger.LogInformation("CreateRequestClient()");

            using var req = client.Create(new ValidateAddressesRequest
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
            });

            logger.LogInformation("ClientCreate()");

            var response = await req.GetResponse<ValidateAddressesResponse>();

            logger.LogInformation("GetResponse()");

            return response.Message;
        }
    }
}
