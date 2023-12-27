#if DEBUG
namespace Light.Easy.Dsl.Web.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]")]
    // [Authorize(Policy = Policies.Authenticated)]
    public class TestController : EasyBaseController
    {
        private readonly IBus bus;
        private readonly IMongoService mongo;

        public TestController(IBus bus,
            IMongoService mongo)
        {
            this.bus = bus;
            this.mongo = mongo;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(OperationContextTyped<CustomerDTO> context)
        {
            // https://github.com/JamesNK/Newtonsoft.Json/issues/1713
            EasyPrincipal principal = EasyPrincipal.ForDemo("99999999-004");
            PrincipalDTO serializedPrincipal = new PrincipalDTO
            {
                Firstname = principal.Firstname,
                RetailerName = principal.RetailerName,
                Surname = principal.Surname,
                UnitySalesId = principal.UnitySalesId,
                VoId = principal.VoId,
                Username = principal.Username,
                VPKN = principal.VPKN,
                IsDealer = principal.IsDealer,
                IdentityName = principal.Identity.Name
            };
            context.PrincipalDTO = serializedPrincipal;
            context.Unwrap();

            // await this.bus.Publish(context);

            var requestClient = this.bus.CreateRequestClient<OperationContextTyped<CustomerDTO>>();
            var response = await requestClient.GetResponse<ProcessDTO>(context, default, RequestTimeout.None);
            return this.Ok(response.Message);
        }
    }
}
#endif