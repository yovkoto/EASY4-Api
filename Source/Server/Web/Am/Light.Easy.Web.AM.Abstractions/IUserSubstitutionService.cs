namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IUserSubstitutionService : IReadWriteService<UserSubstitutionDTO>
    {
        Task<IEnumerable<UserSubstitutionDTO>> Filter(string needle);
    }
}
