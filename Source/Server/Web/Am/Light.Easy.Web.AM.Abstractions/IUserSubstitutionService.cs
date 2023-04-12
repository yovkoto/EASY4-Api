namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.AM.Domain.Filter;
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Threading.Tasks;

    public interface IUserSubstitutionService : IReadWriteService<UserSubstitutionDTO>
    {
        Task<UserSubFilterResponse> Filter(IPrincipal principal, UserSubFilterCriteria model);
    }
}
