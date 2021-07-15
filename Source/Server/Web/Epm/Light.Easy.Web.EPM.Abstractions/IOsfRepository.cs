namespace Light.Easy.Web.EPM.Abstractions
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System.Threading.Tasks;

    public interface IOsfRepository : IReadWriteRepository<OsfPropertyMap, int>
    {
        Task Add(OsfPropertyMap entity);

        Task Update(OsfPropertyMap entity);

        Task Remove(OsfPropertyMap entity);
    }
}
