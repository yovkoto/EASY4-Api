namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Osf.Domain.Lead.Request.App;
    using Light.Easy.Osf.Domain.Lead.Response;

    public interface ILeadService
    {
        Task<EasyList<CreateLeadResponseObject>> CreateLead(CreateLeadAppRequest request);

        Task<SearchLeadResponse> SearchLead(SearchLeadAppRequest request);

        Task<SearchLeadResponseMsisdn> SearchLeadByMsisdn(SearchLeadAppRequest request);

        Task UpdateLead(UpdateLeadAppRequest request);
    }
}
