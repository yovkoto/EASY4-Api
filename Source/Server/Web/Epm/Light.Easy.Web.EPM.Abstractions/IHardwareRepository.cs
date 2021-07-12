namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System.Threading.Tasks;

    public interface IHardwareRepository : IReadWriteRepository<Hardware, int>
    {
        Task Add(Hardware entity);

        Task Update(Hardware entity);

        Task Remove(Hardware entity);
    }
}
