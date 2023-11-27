namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Security;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;


    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class AvailabilityController : ControllerBase
    {
        private readonly IBus bus;

        public AvailabilityController(IBus bus)
        {
            this.bus = bus;
        }


        //[HttpPost("[action]")]
        //public async Task<Domain.Address.Messages.CheckAvailabilityResponse> Validate(OperationContextTyped<ValidateAddressesRequest> request)
        //{
        //    request.Unwrap();

        //    var model = request.GetModel();

        //    var client = this.bus.CreateRequestClient<ValidateAddressesRequest>();

        //    using var req = client.Create(new ValidateAddressesRequest
        //    {
        //        ApiKey = model.ApiKey,

        //        Addresses = model.Addresses,

        //        Firstname = model.Firstname,
        //        Surname = model.Surname,
        //        AcademicTitle = model.AcademicTitle,
        //        BirthDate = model.BirthDate,
        //        Gender = model.Gender,

        //        Market = model.Market,
        //        RetailerId = model.RetailerId,
        //        TariffIdentifier = model.TariffIdentifier,
        //        Type = model.Type
        //    });

        //    var response = await req.GetResponse<Domain.Address.Messages.CheckAvailabilityResponse>();

        //    return response.Message;
        //}
    }
}
