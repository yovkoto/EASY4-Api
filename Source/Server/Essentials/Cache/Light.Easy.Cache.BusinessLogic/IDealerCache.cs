namespace Light.Easy.Cache.BusinessLogic
{
    using Light.Easy.Cache.Domain;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IDealerCache
    {
        public Task<List<Dealer>> CacheDealers();
        public List<Dealer> FetchDealersFromDataSource();
        public Dealer GetDealer(string id);
        public void ResetDealersCache();
    }
}
