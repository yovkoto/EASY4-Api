namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IGroupRepository : IReadWriteRepository<Group>
    {
    }
}
