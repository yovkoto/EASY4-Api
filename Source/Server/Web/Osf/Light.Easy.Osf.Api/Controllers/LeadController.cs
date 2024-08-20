namespace Light.Easy.Osf.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Lead.Request;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]/[action]")]
    public class LeadController : ApiController
    {
        private readonly ILeadService leadService;

        public LeadController(ILeadService leadService)
        {
            this.leadService = leadService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateLeadRequest request)
        {
            return this.Ok(await this.leadService.CreateLead(request));
        }

        [HttpPost]
        public async Task<IActionResult> Search(SearchLeadRequest request)
        {
            return this.Ok(await this.leadService.SearchLead(request));
        }
    }
}
