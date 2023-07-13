namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;

    public interface IOptionService : IReadWriteService<Option>
    {
        Task<Option> GetCached(string key);
    }
}
