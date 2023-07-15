namespace Light.Easy.Web.AM.Abstractions
{
    using System.Security.Principal;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.AM.Domain.Filter;

    public interface IUserSubstitutionService : IReadWriteService<UserSubstitutionDTO>
    {
        Task<UserSubFilterResponse> Filter(IPrincipal principal, UserSubFilterCriteria model);
    }
}
