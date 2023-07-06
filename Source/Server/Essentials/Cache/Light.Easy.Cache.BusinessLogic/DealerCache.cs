namespace Light.Easy.Cache.BusinessLogic
{
    using Light.Easy.Cache.Domain;
    using Light.Easy.Domain.Shared.Utils;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Domain.Abstractions;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using System.Linq;
    using Light.Easy.Cache.Redis;

    public class DealerCache : IDealerCache
    {
        private readonly ICache _cache;
        public string Key { get { return $"cache:dealers:".GlobalClean(); } }
        public DealerCache(ICache cache)
        {
            _cache = cache;
        }

        public async Task<List<Dealer>> CacheDealers()
        {
            if (_cache.GetObject<List<Dealer>>(Key) != null)
            {
                List<Dealer> cachedValue = _cache.GetObject<List<Dealer>>(Key);
                return cachedValue;
            }

            List<Dealer> fetchedDealers = FetchDealersFromDataSource();
            await _cache.SetObjectAsync(Key, fetchedDealers);
            return fetchedDealers;
        }

        public List<Dealer> FetchDealersFromDataSource()
        {
            EasyContainer amBase = ContainerContext.Current.Configuration.Global.Containers.Where(connection => connection.Key == "am").First();
            NetResult res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Get,
                Url = $"{amBase.Url}/account/get/dealers",
                Headers = new Dictionary<string, string>
                {
                    {
                        HttpHeaders.Authorization,
                        $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}"
                    }
                },
            });

            if (res.StatusCode != HttpStatusCode.OK)
                return new List<Dealer>();

            List<Dealer>? fetchedDealers = JsonConvert.DeserializeObject<List<Dealer>>(res.Raw);
            return fetchedDealers!;
        }

        public Dealer GetDealer(string id)
        {
            var dealers = CacheDealers();
            Dealer dealer = dealers.Result.Where(d => d.Id == id).FirstOrDefault();
            return dealer;
        }

        public async void ResetDealersCache()
        {
            if (_cache.GetObject<List<Dealer>>(Key) != null)
                await _cache.RemoveAsync(Key);
            List<Dealer> fetchedDealers = FetchDealersFromDataSource();
            await _cache.SetObjectAsync(Key, fetchedDealers);
        }
    }
}
