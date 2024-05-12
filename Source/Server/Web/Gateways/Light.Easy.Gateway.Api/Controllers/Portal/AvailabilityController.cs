namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models.Base;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Domain.Shared.Extensions;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Messaging.Tools;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Web.EPM.Domain;
    using Newtonsoft.Json;

    [ApiController]
    [Route("portal/[controller]")]
    [Authorize]
    public class AvailabilityController : EasyBaseController
    {
        private readonly IBus bus;

        private readonly IMongoService mongo;

        public AvailabilityController(
            IBus bus,
            IMongoService mongo)
        {
            this.bus = bus;

            this.mongo = mongo;
        }

        /// <summary>
        /// Simple case where the result of the availability is being delivered directly to the output. Sample request GET: .../portal/Availability?address.zip=50823&address.city=Köln&address.nr=126&address.street=Vogelsanger Str.&brands[0]=cable&brands[1]=dsl.
        /// </summary>
        /// <param name="model">Object of type <see cref="AvailabilityRequest"/>.</param>
        /// <returns>An object of <see cref="AvailabilityResponse"/>.</returns>asd
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] AvailabilityRequest model)
        {
            return await EasyWrapper<AvailabilityResponse>.RunAutoAsync<AvailabilityResponse, object>(
                async () =>
                {
                    var id = Guid.NewGuid();

                    // we store the OC in mongo to have a clue what should be done in the epos-related availability e.g. DSL.
                    using (var ctx = new EasyOperationService(
                        this.mongo,
                        new OperationContext()
                        {
                            Id = id,
                            Reaction = new OperationReaction()
                            {
                                Type = EOperationResponse.BusResponse
                            },
                            Model = new AvailabilityRequest(model.Brands)
                            {
                                OperationId = id,
                                CorrelationId = Guid.NewGuid(),
                                Reaction = new OperationReaction()
                                {
                                    Type = EOperationResponse.BusResponse
                                },
                                Address = model.Address,
                                Token = EasyPrincipal.GetAuth(this.HttpContext)
                            }
                        }))
                    {

                        // todo: (2024-01-24) sm: append autorization.
                        var client = this.bus.CreateRequestClient<AvailabilityRequest>();

                        Response<AvailabilityResponse> response = await client.GetResponse<AvailabilityResponse>(ctx.Current.Model, default, RequestTimeout.None);

                        return response.Message;
                    }
                },
                null, null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Deliver(OperationContextTyped<AvailabilityRequest> context)
        {
            // context.reaction should contain the hub configuration to push the response to.
            // thew new operation contains the destination where the results should be delivered -> take model and assign reaction.
            // transation of code ->
            // 1. create a new context.
            // 2. reaction should be the destination of this availability => al microservices should deliver their responses there. !!! this is not the desired delivery, just collection.
            using (var ctx = new EasyOperationService(this.mongo, EasyOperationService.Wrap(context.Unwrap(), new OperationReaction()
            {
                Type = EOperationResponse.Bus,
                Url = ContainerContext.Current.FindEndpoint(Constants.MessageEndpoints.AvailabilityResponse).Url,
                TypeConsumer = typeof(AvailabilityBrand).GetShortTypeName()
            })))
            {
                // create process and assign to context.
                ctx.Current.Model = EasyProcessService.CreateAvailability(ctx.Current);

                // publish request to start the saga. OperationId is assigned inside of GetInitialModel.
                await this.bus.Publish<AvailabilityRequest>((AvailabilityRequest)ctx.Current.GetInitialModel(), context => { context.SetPrincipal(this.Principal); });

                // return an dummy result with the same id.
                return this.Ok(new OperationContextResponse(context.Id));
            }
        }
    }
}
