namespace Light.Easy.Web.Support.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Web.Support.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class AggregatedSettingsController : ControllerBase
    {
        private readonly ISettingsAggregatorService _settingsAggregatorService;

        public AggregatedSettingsController(ISettingsAggregatorService settingsAggregatorService)
        {
            this._settingsAggregatorService = settingsAggregatorService;
        }


        [HttpGet("all")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllSettings(
        [FromQuery] string? containers = null,
        [FromQuery] string? sections = null,
        [FromQuery] string? values = null)
        {
            try
            {
                var results = await this._settingsAggregatorService.GetAllSettingsAsync(containers, sections, values);
                return this.Ok(results);
            }
            catch (InvalidOperationException ex)
            {
                return this.BadRequest(ex.Message);
            }
        }
    }
}
