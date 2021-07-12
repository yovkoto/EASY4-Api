namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System.Threading.Tasks;

    public interface IOptionRepository : IReadWriteRepository<Option, int>
    {
        Task Add(Option entity);

        Task Update(Option entity);

        Task Remove(Option entity);
    }
}
