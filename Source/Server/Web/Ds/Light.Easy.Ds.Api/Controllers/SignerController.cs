namespace Light.Easy.Ds.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using Light.Easy.Ds.Domain.Dtos;
    using Light.Easy.Ds.Domain.Messages;
    using Light.Easy.Ds.Domain.Settings;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class SignerController : EasyBaseController
    {
        private readonly DsSettings settings;
        private readonly IBus bus;
        private readonly ILogger<SignerController> logger;
        private readonly ISignerService signerService;

        public SignerController(
            IOptions<DsSettings> settings,
            IBus bus, 
            ILogger<SignerController> logger,
            ISignerService signerService)
        {
            this.settings = settings.Value;
            this.bus = bus;
            this.logger = logger;
            this.signerService = signerService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Initiate(SignStartRequest request)
        {
            this.logger.LogInformation($"Signer Initiate called: {request.OrderId}");

            var client = this.bus.CreateRequestClient<SignStartRequestMessage>();

            using (var req = client.Create(new { request.OrderId, request.Email, request.Gender, request.Firstname, request.Surname, request.Username, request.Pdf, request.Callback, request.Consent, request.Brand }, timeout: RequestTimeout.None))
            {
                var response = await req.GetResponse<SignStartResponse>();
                return this.Ok(response.Message);
            }
        }

        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<IActionResult> OnFinal(string orderId, string @ref)
        {
            this.logger.LogInformation($"Signer OnFinal: {orderId} {@ref}");

            await this.bus.Publish<ISignCallbackMessage>(new { Ref = @ref });
            // todo: (sm 2023-11-27) -> kp: ok is not ok if ref not found - pls 404
            return this.Ok();
        }

        /// <summary>
        /// This method will onlz deliver the model for the confirmation.
        /// </summary>
        /// <param name="id">The id of the order being confirmed.</param>
        /// <returns>Damo data for test.</returns>
        [HttpGet]
        [Route("~/[controller]/archive/{id}")]
        public async Task<IActionResult> Archive(string id)
        {
            return this.Ok(await this.signerService.GetArchive(id));
        }

        /// <summary>
        /// This method will exeute the confirmation on the remote system.
        /// </summary>
        /// <param name="id">The id of the order being confirmed.</param>
        /// <returns></returns>
        [HttpPut]
        [Route("~/[controller]/[action]/{id}")]
        public async Task<IActionResult> Confirm(string id)
        {
            return this.Ok(await this.signerService.Archive(id));
        }

        [HttpGet]
        [Route("~/[controller]/[action]/{id}")]
        public async Task<IActionResult> Test(string id)
        {
            return this.Ok(await this.signerService.Process("manual", id));
        }
    }
}
