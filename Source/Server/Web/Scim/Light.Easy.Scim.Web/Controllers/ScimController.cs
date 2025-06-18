namespace Light.Easy.Scim.Web.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using Light.Easy.Scim.BusinessLogic.Abstractions;
    using Light.Easy.Scim.Domain.DTO;
    using System;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using Light.Easy.Scim.BusinessLogic;
    using Microsoft.AspNetCore.Authorization;

    //MS TODO: User/Pass auth (won't use token from Easy, talked to Freddy on 18.06.2025

    [ApiController]
    [Route("v{version:apiVersion}")]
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
        [AllowAnonymous]
        public async Task<IActionResult> CreateAccount([FromBody] AccountTableDto account)
        {
            var result = await accountService.CreateAccountAsync(account);

            if (result.Success)
            {
                // HTTP 201 Created with JSON { "id": "AccountName" }
                return Created(string.Empty, new { id = result.CreatedId });
            }
            else
            {
                // HTTP 400 or 500 based on error message (simplified here as 400)
                return BadRequest(new { detail = result.ErrorDetail });
            }
        }

        [HttpPut("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> UpdateAccount(string id, [FromBody] AccountTableDto account)
        {
            var result = await accountService.UpdateAccountAsync(id, account);

            if (result.Success)
            {
                // HTTP 204 No Content, no payload needed
                return NoContent();
            }
            else
            {
                // 400 or 404 or 500 depending on error, simplified here as 400
                if (result.ErrorDetail.Contains("not found"))
                    return NotFound(new { detail = result.ErrorDetail });
                else
                    return BadRequest(new { detail = result.ErrorDetail });
            }
        }


        [HttpPatch]
        public async Task<IActionResult> AlterAccount([FromRoute] string id, [FromBody] AccountAlterationDto alterationDto)
        {
            try
            {
                //TODO: Get account from database
                var accountDto = new AccountTableDto();

                var processor = new AccountPropertyProcessor(accountDto);
                processor.Apply(alterationDto);

                return Ok(processor.Dto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to alter account: {ex.Message}");
                return generalErrorResult;
            }
        }
    }
}
