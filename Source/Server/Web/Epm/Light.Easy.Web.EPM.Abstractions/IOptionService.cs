namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using System.Threading.Tasks;

    public interface IOptionService : IReadWriteService<Option>
    {
        Task<Option> GetCached(string key);
    }
}
