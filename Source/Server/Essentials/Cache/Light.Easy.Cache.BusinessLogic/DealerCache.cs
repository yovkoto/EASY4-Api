namespace Light.Easy.Cache.BusinessLogic
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Cache.Domain;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class DealerCache : IDealerCache
    {
        private readonly ICache _cache;

        public string Key
        {
            get { return $"cache:dealers:".GlobalClean(); }
        }

        public DealerCache(ICache cache)
        {
            this._cache = cache;
        }

        public async Task<List<Dealer>> CacheDealers()
        {
            if (this._cache.GetObject<List<Dealer>>(this.Key) != null)
            {
                List<Dealer> cachedValue = this._cache.GetObject<List<Dealer>>(this.Key);
                return cachedValue;
            }

            List<Dealer> fetchedDealers = this.FetchDealersFromDataSource();
            await this._cache.SetObjectAsync(this.Key, fetchedDealers);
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
            {
                return new List<Dealer>();
            }

            List<Dealer>? fetchedDealers = JsonConvert.DeserializeObject<List<Dealer>>(res.Raw);
            return fetchedDealers!;
        }

        public Dealer GetDealer(string id)
        {
            var dealers = this.CacheDealers();
            Dealer dealer = dealers.Result.Where(d => d.Id == id).FirstOrDefault();
            return dealer;
        }

        public async void ResetDealersCache()
        {
            if (this._cache.GetObject<List<Dealer>>(this.Key) != null)
            {
                await this._cache.RemoveAsync(this.Key);
            }

            List<Dealer> fetchedDealers = this.FetchDealersFromDataSource();
            await this._cache.SetObjectAsync(this.Key, fetchedDealers);
        }
    }
}
