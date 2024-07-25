namespace Light.Easy.Cache.BusinessLogic
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Cache.Domain;

    public interface IDealerCache
    {
        Task<List<Dealer>> CacheDealers();

        List<Dealer> FetchDealersFromDataSource();

        Task<Dealer> GetDealerAsync(string id);

        void ResetDealersCache();
    }
}
