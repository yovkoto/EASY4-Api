namespace Light.Easy.Cache.BusinessLogic
{
    using Light.Easy.Cache.Domain;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IDealerCache
    {
        Task<List<Dealer>> CacheDealers();

        List<Dealer> FetchDealersFromDataSource();

        Task<Dealer> GetDealerAsync(string id);

        void ResetDealersCache();
    }
}
