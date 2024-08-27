namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.Lead.Request.App;
    using Light.Easy.Osf.Domain.Lead.Request.External;
    using Light.Easy.Osf.Domain.Lead.Response;

    public interface ILeadService
    {
        Task<CreateLeadResponse> CreateLead(CreateLeadExternalRequest request);

        Task<SearchLeadResponse> SearchLead(SearchLeadAppRequest request);

        Task UpdateLead(UpdateLeadAppRequest request);
    }
}
