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
        /// Simple case where the result of the portfolio process is being delivered directly to the output.
        /// </summary>
        /// <returns>An object of <see cref="AvailabilityResponse"/>.</returns>asd
        /*
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return await EasyWrapper<AvailabilityResponse>.RunAutoAsync<AvailabilityResponse, object>(
                async () =>
                {
                    var request = new PortfolioRequest("cable,dsl".Split(',').ToArray())
                    {
                        CorrelationId = Guid.NewGuid(),
                        Reaction = new OperationReaction()
                        {
                            Type = EOperationResponse.BusResponse
                        },
                        Token = EasyPrincipal.GetAuth(this.HttpContext)
                    };

                    // todo: (2024-01-24) sm: append autorization.
                    var client = this.bus.CreateRequestClient<PortfolioRequest>();

                    Response<AvailabilityResponse> response = await client.GetResponse<AvailabilityResponse>(request, default, RequestTimeout.None);

                    // todo: (2024-01-28) sm: has to be automatic.
                    foreach (var v in response.Message.Collection.Values)
                    {
                        v.Data = JsonConvert.DeserializeObject<BrandEPM>(v.Raw);

                        v.Raw = null;
                    }

                    return response.Message;
                },
                null, null);
        }
        */

        [HttpPost("[action]")]
        public async Task<IActionResult> Deliver(OperationContextTyped<AvailabilityRequest> context)
        {
            // context.reaction should contain the hub configuration to push the response to.
            // thew new operation contains the destination where the results should be delivered
            using (var ctx = new EasyOperationService(this.mongo, EasyOperationService.Wrap(context.Unwrap(), new OperationReaction()
            {
                Type = EOperationResponse.Bus,
                Url = ContainerContext.Current.FindEndpoint(Constants.MessageEndpoints.AvailabilityResponse).Url,
                TypeConsumer = typeof(AvailabilityBrand).GetShortTypeName(),
            })))
            {
                // create process and assign to context.
                ctx.Current.Model = EasyProcessService.CreateAvailability(ctx.Current);

                // publish request to start the saga. OperationId is assigned inside of getmodel.
                // await this.bus.PublishToEndpoint<AvailabilityRequest>(ContainerContext.Current.FindEndpoint(Constants.MessagePools.Availability), (AvailabilityRequest)ctx.Current.GetInitialModel());
                await this.bus.Publish<AvailabilityRequest>((AvailabilityRequest)ctx.Current.GetInitialModel(), context => { context.SetPrincipal(this.Principal); });

                // return an dummy result with the same id.
                return this.Ok(new OperationContextResponse(context.Id));
            }
        }
    }
}
