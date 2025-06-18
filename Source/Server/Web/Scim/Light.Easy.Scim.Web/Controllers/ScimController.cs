namespace Light.Easy.Scim.Web.Controllers
{
    using Light.Easy.Domain.Security;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using Light.Easy.Scim.BusinessLogic.Abstractions;
    using Light.Easy.Scim.Domain.DTO;
    using System;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using Light.Easy.Scim.BusinessLogic;

    //MS TODO: User/Pass auth (won't use token from Easy, talked to Freddy on 18.06.2025

    [ApiController]
    [Route("v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ScimController : Controller
    {
        private IAccountService accountService;
        private readonly ILogger<ScimController> logger;

        private ObjectResult generalErrorResult => StatusCode(500, "An unexpected error occurred.");

        public ScimController(IAccountService accountService, ILogger<ScimController> logger)
        {
            this.accountService = accountService;
            this.logger = logger;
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
                logger.LogError(ex, $"Error during account creation: {ex.Message}");
                return generalErrorResult;
            }
        }

        [HttpPatch]
        public async Task<IActionResult> AlterAccount([FromRoute] string id, [FromBody] AccountAlterationDto alterationDto)
        {
            try
            {
                //TODO: Get account from database
                var accountDto = new AccountTableDto();

                var processor = new AccountPropertyProcessor(accountDto, this.logger);
                processor.Apply(alterationDto);

                return Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to alter account: {ex.Message}");
                return generalErrorResult;
            }
        }
    }
}
