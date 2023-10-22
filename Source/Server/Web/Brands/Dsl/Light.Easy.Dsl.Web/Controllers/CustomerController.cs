#if DEBUG
namespace Light.Easy.Dsl.Web.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class CustomerController : ControllerBase
    {
        private readonly IBus bus;
        private readonly IMongoService mongo;

        public CustomerController(
            IBus bus,
            IMongoService mongo)
        {
            this.bus = bus;
            this.mongo = mongo;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(OperationContextTyped<CustomerLogin> context)
        {
            using (var ctx = new EasyOperationService(this.mongo, EasyOperationService.Wrap(context, new OperationReaction
            {
                Type = EOperationResponse.Callback,
                Url = NetPath.Combine(ContainerContext.Current.Url, "customer/callback")
            })))
            {
                using (var proc = new EasyProcessService(this.mongo, EasyProcessService.CreateLogin(ctx.Current.Child)))
                {
                    var requestClient = this.bus.CreateRequestClient<OperationContextTyped<CustomerLogin>>();

                    var response = await requestClient.GetResponse<ProcessDTO>(context, default, RequestTimeout.None);
                }
            }

            return null;
        }

        [HttpPost("callback")]
        public async Task<IActionResult> Callback(OperationContextTyped<ProcessDTO> context)
        {
            return null;
        }
    }
}
#endif