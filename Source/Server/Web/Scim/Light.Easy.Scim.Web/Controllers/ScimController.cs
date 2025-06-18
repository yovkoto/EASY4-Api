namespace Light.Easy.Scim.Web.Controllers
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Scim.BusinessLogic.Clients;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using Light.Easy.Scim.BusinessLogic.Abstractions;
    using Light.Easy.Scim.Domain.DTO;
    using System;

    [ApiController]
    [Route("v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ScimController : Controller

    {
        private IAccountService accountService;
        private readonly ILogger<ScimController> logger;

        public ScimController(IAccountService accountService, ILogger<ScimController> logger)
        {
            this.accountService = accountService;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Confirm([FromBody] OperationContextTyped<OrderConfirmDTO> context)
        {
            context.Principal = EasyPrincipal.FromContext(HttpContext);

            logger.LogInformation($"Booking (step activate) by: {context.Principal.Identity.Name}");

            var response = await ((SampleExternalServiceClient)this.accountService).ConfirmAsync(context.Unwrap(HttpContext));

            if (response.Error != null)
            {
                logger.LogError($"Error - {response.Error.Message}");

                if (int.TryParse(response.Error.ErrorCode, out int statusCode))
                {
                    return StatusCode(statusCode, response.Error.Item);
                }

                return StatusCode(500, "An unexpected error occurred.");
            }

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromBody] AccountTableDto account)
        {
            var user = EasyPrincipal.FromContext(HttpContext);

            logger.LogInformation($"Account creation triggered by: {user.Identity.Name}");

            try
            {
                await accountService.CreateAccountAsync(account);
                return Ok("Account created successfully.");
            }
            catch (Exception ex)
            {
                logger.LogError($"Error during account creation: {ex.Message}");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpPatch]
        public async Task<IActionResult> AlterAccount([FromRoute] string id, [FromBody] AccountAlterationDto alterationDto)
        {
            return null;
        }
    }
}
