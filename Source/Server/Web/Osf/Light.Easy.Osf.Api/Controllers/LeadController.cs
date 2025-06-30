namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Lead.Request.App;
    using Light.Easy.Osf.Domain.Lead.Response;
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
            return await EasyWrapper<EasyList<CreateLeadResponseObject>>.RunAutoAsync<EasyList<CreateLeadResponseObject>, object>(
                async () =>
                {
                    return await this.leadService.CreateLead(request);
                },
                null, null);
        }

        [HttpPost]
        public async Task<IActionResult> Search(SearchLeadAppRequest request)
        {
            return await EasyWrapper<SearchLeadResponse>.RunAutoAsync<SearchLeadResponse, object>(
                async () =>
                {
                    return await this.leadService.SearchLead(request);
                },
                null, null);
        }

        [HttpPost("~/[controller]/search/msisdn")]
        public async Task<IActionResult> SearchMsisdn(SearchLeadAppRequest request)
        {
            return await EasyWrapper<SearchLeadResponseMsisdn>.RunAutoAsync<SearchLeadResponseMsisdn, object>(
                async () =>
                {
                    return await this.leadService.SearchLeadByMsisdn(request);
                },
                null, null);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateLeadAppRequest request)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    await this.leadService.UpdateLead(request);
                    return new VoidResponseDTO();
                },
                null, null);
        }
    }
}
