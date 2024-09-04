namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Lead.Request.App;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("[controller]/[action]")]
    public class LeadController : ApiController
    {
        private readonly ILeadService leadService;

        public LeadController(ILeadService leadService)
        {
            this.leadService = leadService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateLeadAppRequest request)
        {
            return this.Ok(await this.leadService.CreateLead(request));
        }

        [HttpPost]
        public async Task<IActionResult> Search(SearchLeadAppRequest request)
        {
            return this.Ok(await this.leadService.SearchLead(request));
        }

        [HttpPost("~/[controller]/search/msisdn")]
        public async Task<IActionResult> SearchMsisdn(SearchLeadAppRequest request)
        {
            var result = await this.leadService.SearchLeadByMsisdn(request);
            if (result == null)
            {
                return this.NotFound();
            }

            return this.Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateLeadAppRequest request)
        {
            await this.leadService.UpdateLead(request);
            return this.Ok();
        }
    }
}
