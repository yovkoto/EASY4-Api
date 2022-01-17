namespace Light.Easy.Cable.Web.Controllers
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Security.Claims;
    using System.Threading.Tasks;
    using System.IdentityModel.Tokens;
    using System.IdentityModel.Tokens.Jwt;
    using Newtonsoft.Json;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using System;
    using System.Net.Http;

    [ApiController]
    [Route("[controller]")]
    public class BookingController : Controller
    {
        private readonly ICableService brandService;
        private readonly ILogger logger;
        private readonly IBus bus;

        public BookingController(ICableService brandService, ILogger<BookingController> logger, IBus bus)
        {
            this.brandService = brandService;
            this.logger = logger;
            this.bus = bus;
        }

        //[HttpPost("[action]")]
        //public async Task<IActionResult> Initiate([FromBody] OperationContextTyped<ProcessDTO> context)
        //{
        //    context.Unwrap();

        //    context.Data = new OperationData()
        //    {
        //        Authorization = Request.Headers["Authorization"]
        //    };


        //    await this.bus.Publish<Messaging.Messages.IOrderStartRequestMessage>(new
        //    {
        //        OperationContext = context,
        //        CorrelationId = context.Id //NewId.NextGuid()
        //    });

        //    return Ok();

        //return await EasyWrapper<OrderDTO>.RunAutoAsync<OrderDTO, OperationContextTyped<ProcessDTO>>(async () =>
        //{
        //    return await this.brandService.InitiateAsync(context);
        //},
        //context,
        //null);
    //}
    [HttpPost("[action]")]
    public async Task<IActionResult> Initiate([FromBody] OperationContextTyped<ProcessDTO> context)
    {
        var client = this.bus.CreateRequestClient<Messaging.Messages.IOrderStartRequestMessage>();
        using var request = client.Create(new
        {
            CorrelationId = context.Id,
            OperationContext = context
        });
            //var response = await request.GetResponse<IOrderSendResponse>();
            var rejected =  await request.GetResponse<IOrderSendRejectedResponse>();
            //var notFound = request.GetResponse<OrderNotFound>();

            //await Task.WhenAll(response, rejected).ConfigureAwait(false);
            //var a = await response;
            //var b = await rejected;

            //var reqId = request.RequestId;
            //var result = await Task.WhenAny(response, rejected, notFound).ConfigureAwait(false);
            //var reqIdX = rejected.Result.RequestId;
            //if (result is Task<Response<IOrderSendRejectedResponse>> rejTask)
            //{
            //    var value = await rejTask.ConfigureAwait(false);
            //    return BadRequest($"GetIntAsync completed first: {value.Message.Error}");
            //}
            //else if (result is Task<IOrderSendResponse> responTask)
            //{
            //    var value = await responTask;
            //    //Console.WriteLine($"GetStringAsync completed first: {value}");
            //}

            //if (!result.IsFaulted)
            //{
            //    //var resp = result as IOrderSendResponse;
            //    return Ok("Files are downloaded");// set 
            //}
            //else
            //{
            //    //var msg = await result.Exception.Message;
            //    return BadRequest();
            //}

            //var res = response.Message.Error;
            //if (!string.IsNullOrEmpty(res))
            //{
            //    return BadRequest(res);
            //}
            return Ok();
    }

    [HttpPost("[action]")]
        public async Task<IActionResult> Confirm(OperationContextTyped<ProcessConfirmDTO> context)
        {
            return await EasyWrapper<ContractDTO>.RunAutoAsync<ContractDTO, OperationContextTyped<ProcessConfirmDTO>>(async () =>
            {
                context.Principal = EasyPrincipal.FromContext(HttpContext);

                this.logger.LogInformation($"confirm by: {context.Principal.Identity.Name}");

                return await this.brandService.ConfirmAsync(context.Unwrap());
            },
            context,
            null);
        }
    }
}
