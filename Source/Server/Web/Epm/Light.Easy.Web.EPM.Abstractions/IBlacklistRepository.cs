namespace Light.Easy.Web.EPM.Abstractions
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.EPM.Domain.Filter;
    using System.Threading.Tasks;

    public interface IBlacklistRepository : IReadWriteRepository<Blacklist>
    {
        Task<LinqFilterResponse> LinqFilter(BlacklistFilterCriteria model);

        Blacklist Create(Blacklist entity);

        Task<Blacklist> UpdateItem(Blacklist entity);

        Task<Blacklist> DeleteItem(string id);
    }
}