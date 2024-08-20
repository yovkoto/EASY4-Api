namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.Lead.Request;
    using Light.Easy.Osf.Domain.Lead.Response;

    public interface ILeadService
    {
        Task<CreateLeadResponse> CreateLead(CreateLeadRequest request);

        Task<SearchLeadResponse> SearchLead(SearchLeadRequest request);
    }
}
