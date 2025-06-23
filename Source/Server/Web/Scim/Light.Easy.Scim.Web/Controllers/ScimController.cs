namespace Light.Easy.Scim.Web.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using Light.Easy.Scim.BusinessLogic.Abstractions;
    using System;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using Light.Easy.Scim.BusinessLogic;
    using System.Linq;
    using Swashbuckle.AspNetCore.Annotations;
    using Microsoft.AspNetCore.Authorization;
    using Light.Easy.Scim.Domain.Classes.DTO.Own;
    using Microsoft.AspNetCore.Http.HttpResults;
    using System.Diagnostics;
    using Light.Easy.Domain.Common.Extensions;

    [Authorize(AuthenticationSchemes = "Basic")]
    [ApiController]
    [Route("v{version:apiVersion}")]
    [ApiVersion("1.0")]
    public class ScimController : Controller
    {
        private const string CreationTag = "Creation";
        private const string UpdateTag = "Update";
        private const string RetrievalTag = "Retrieval";
        private const string DeleteTag = "Delete";

        private IAccountService accountService;
        private readonly ILogger<ScimController> logger;

        private ObjectResult generalErrorResult => StatusCode(500, "An unexpected error occurred.");

        public ScimController(IAccountService accountService, ILogger<ScimController> logger)
        {
            this.accountService = accountService;
            this.logger = logger;
        }

        private async Task<IActionResult> GetAccountByIdInner(string id)
        {
            try
            {
                var account = await accountService.GetAccountByIdAsync(id);
                if (account == null)
                {
                    return NotFound($"No account found with ID '{id}'.");
                }

                return Ok(account);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Error retrieving account with ID '{id}'.");
                return generalErrorResult;
            }
        }

        [SwaggerOperation("Retrieve a single account.", Tags = [RetrievalTag])]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccountById(string id)
        {
            return await GetAccountByIdInner(id);
        }

        [SwaggerOperation("Retrieve all accounts.", Tags = [RetrievalTag])]
        [HttpGet]
        public async Task<IActionResult> GetAllAccounts()
        {
            try
            {
                var accounts = await accountService.GetAllAccountsAsync();

                if (accounts == null || !accounts.Any())
                    return NoContent();

                return Ok(accounts);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving all accounts.");
                return generalErrorResult;
            }
        }

        [SwaggerOperation("Create an account.", Tags = [CreationTag])]
        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromBody] ScimAccountDto account)
        {
            try
            {
                var result = await accountService.CreateAccountAsync(account);
                if (result.Success)
                {
                    return Created(string.Empty, new { id = result.CreatedId, name = result.CreatedName });
                }
                else
                {
                    return BadRequest(new { detail = result.ErrorDetail });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { detail = ex.ToDetailedString() }); 
            }
        }

        [SwaggerOperation("Update an account.", Tags = [UpdateTag])]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAccount(string id, [FromBody] ScimAccountDto account)
        {
            try
            {
                var result = await accountService.UpdateAccountAsync(id, account);

                if (result.Success)
                {
                    // HTTP 200 OK (or 204 No Content if you prefer)
                    return Ok();
                }
                else
                {
                    if (result.ErrorDetail != null && result.ErrorDetail.Contains("not found"))
                        return NotFound(new { detail = result.ErrorDetail });
                    else
                        return BadRequest(new { detail = result.ErrorDetail });
                }
            }
            catch (Exception ex)
            {
                // Log the exception here for troubleshooting
                logger.LogError(ex, $"Error updating account with id {id}: {ex.Message}");

                // Return a generic 500 error response
                return generalErrorResult;
            }
        }

        [SwaggerOperation("Change a single account property.", Tags = [UpdateTag])]
        [HttpPatch]
        [Route("{id}")]
        public async Task<IActionResult> AlterSingleAccountProperty([FromRoute] string id, [FromBody] AccountAlterationRequest alterationDto)
        {
            try
            {
                var getAccountResult = await GetAccountByIdInner(id);

                if (getAccountResult is OkObjectResult ok)
                {
                    var value = ok.Value;

                    if (value is ScimAccountDto account)
                    {
                        var processor = new AccountPropertyProcessor(accountService, account);

                        var updateAccountEntityInDB = await processor.ApplyAsync(alterationDto);

                        if (updateAccountEntityInDB)
                        {
                            return await UpdateAccount(id, processor.Dto);
                        }

                        return Ok();
                    }

                    return StatusCode(500, $"Unexpected DAL return type: {value.GetType().Name}.");
                }

                return getAccountResult;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to alter account: {ex.Message}");
                return generalErrorResult;
            }
        }

        [SwaggerOperation("Delete an account.", Tags = [DeleteTag])]
        [HttpDelete]
        [AllowAnonymous]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAccount([FromRoute] string id)
        {
            try
            {
                var result = await accountService.DeleteAccountAsync(id);
                if (result.Success)
                {
                    return Ok();
                }
                else
                {
                    return NotFound(new { detail = result.ErrorDetail });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { detail = ex.ToDetailedString() }); 
            }
        }

    }
}
