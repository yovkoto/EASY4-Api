namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Lead.Request.App;
    using Light.Easy.Osf.Domain.Lead.Request.External;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("[controller]/[action]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class LeadController : ApiController
    {
        private readonly ILeadService leadService;

        public LeadController(ILeadService leadService)
        {
            this.leadService = leadService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateLeadExternalRequest request)
        {
            return this.Ok(await this.leadService.CreateLead(request));
        }

        [HttpPost]
        public async Task<IActionResult> Search(SearchLeadAppRequest request)
        {
            return this.Ok(await this.leadService.SearchLead(request));
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateLeadAppRequest request)
        {
            await this.leadService.UpdateLead(request);
            return this.Ok();
        }
    }
}
