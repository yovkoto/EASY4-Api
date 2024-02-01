namespace Light.Easy.Web.EPM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.EPM.Domain.Filter;
    using System.Threading.Tasks;

    public interface IBlacklistService : IReadWriteService<Blacklist>
    {
        Task<Blacklist> GetCached(string key);

        Task<LinqFilterResponse> LinqFilter(BlacklistFilterCriteria model);

        Blacklist Create(Blacklist entity);

        Task UpdateItem(Blacklist entity);

        Task DeleteItem(string id);
    }
}