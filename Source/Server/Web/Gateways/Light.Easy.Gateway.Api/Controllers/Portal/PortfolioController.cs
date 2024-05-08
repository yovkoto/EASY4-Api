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
    using Newtonsoft.Json;
    using Light.Easy.Web.EPM.Domain;

    [ApiController]
    [Route("portal/[controller]")]
    [Authorize]
    public class PortfolioController : EasyBaseController
    {
        private readonly IBus bus;

        private readonly IMongoService mongo;

        public PortfolioController(
            IBus bus,
            IMongoService mongo)
        {
            this.bus = bus;

            this.mongo = mongo;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Deliver(OperationContextTyped<PortfolioRequest> context)
        {
            // todo: (2024-01-28) sm: validate reaction settings.

            // todo: (2024-02-06) sm: do smarter :)
            var model = (PortfolioRequest)context.Model;
            model.Reaction = context.Reaction;
            model.Token = EasyPrincipal.GetAuth(this.HttpContext);

            // publish request to start the saga.
            await this.bus.Publish<PortfolioRequest>(
                context.Model,
                context => { context.SetPrincipal(this.Principal); });

            // return an dummy result with the same id.
            return this.Ok(new OperationContextResponse(context.Id));
        }

        /// <summary>
        /// Simple case where the result of the portfolio process is being delivered directly to the output.
        /// </summary>
        /// <returns>An object of <see cref="PortfolioResponse"/>.</returns>asd
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return await EasyWrapper<PortfolioResponse>.RunAutoAsync<PortfolioResponse, object>(
                async () =>
                {
                    var request = new PortfolioRequest("otelo,dsl".Split(',').ToArray())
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

                    Response<PortfolioResponse> response = await client.GetResponse<PortfolioResponse>(request, default, RequestTimeout.None);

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
    }
}
