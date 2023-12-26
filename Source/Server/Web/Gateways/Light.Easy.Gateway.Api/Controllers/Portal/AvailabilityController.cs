namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Gateway.Domain.Address.Messages;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    [ApiController]
    [Route("portal/[controller]")]
    [Authorize]
    public class AvailabilityController : EasyBaseController
    {
        private readonly IBus bus;

        public AvailabilityController(IBus bus)
        {
            this.bus = bus;
        }


        [HttpPost("[action]")]
        public async Task<CheckAvailabilityResponse> Check(OperationContextTyped<CheckAvailabilityRequest> request)
        {
            request.Unwrap();

            var model = request.GetModel();
            model.Address.Void = "40860099";
            var client = this.bus.CreateRequestClient<CheckAvailabilityRequest>();

            using var req = client.Create(new CheckAvailabilityRequest
            {
                Address = model.Address,
                CorrelationId = Guid.NewGuid()
            });

            var response = await req.GetResponse<CheckAvailabilityResponse>();

            return response.Message;
        }
    }
}
