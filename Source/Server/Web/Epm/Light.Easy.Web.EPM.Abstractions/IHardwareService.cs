namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;

    public interface IHardwareService : IReadWriteService<Hardware>
    {
        Task<Hardware> GetCached(string key);

        Task<Dictionary<string, Hardware>> Get();
    }
}
