namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Core.Cache.DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using System.Threading.Tasks;

    public interface IHardwareRepository : IReadWriteRepository<Hardware>
    {
    }
}
