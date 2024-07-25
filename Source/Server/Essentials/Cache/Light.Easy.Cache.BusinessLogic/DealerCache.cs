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
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class DealerCache : IDealerCache
    {
        private readonly ICache cache;

        public DealerCache(ICache cache)
        {
            this.cache = cache;
        }

        public static string Key
        {
            get { return $"cache:dealers:".GlobalClean(); }
        }

        public async Task<List<Dealer>> CacheDealers()
        {
            var cachedValue = this.cache.GetObject<List<Dealer>>(DealerCache.Key);

            if (cachedValue == null || cachedValue.Count == 0)
            {
                cachedValue = this.FetchDealersFromDataSource();

                await this.cache.SetObjectAsync(DealerCache.Key, cachedValue);
            }

            return cachedValue;
        }


        public List<Dealer> FetchDealersFromDataSource()
        {
            EasyContainer amBase = ContainerContext.Current.Configuration.Global.Containers.Where(connection => connection.Key == Constants.Containers.Am).First();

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

        public Dealer FetchSingle(string id)
        {
            EasyContainer amBase = ContainerContext.Current.Configuration.Global.Containers.Where(connection => connection.Key == Constants.Containers.Am).First();

            NetResult res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Get,
                Url = $"{amBase.Url}/account/get/dealer/{id}",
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
                return null;
            }

            return JsonConvert.DeserializeObject<Dealer>(res.Raw);
        }

        public async Task<Dealer> GetDealerAsync(string id)
        {
            var dealers = await this.CacheDealers();

            var dealer = dealers.Where(d => d.Id == id).FirstOrDefault();

            if (dealer == null)
            {
                dealer = await this.GetSingleAndCache(id);
            }

            return dealer;
        }

        public async void ResetDealersCache()
        {
            if (this.cache.GetObject<List<Dealer>>(DealerCache.Key) != null)
            {
                await this.cache.RemoveAsync(DealerCache.Key);
            }

            List<Dealer> fetchedDealers = this.FetchDealersFromDataSource();
            await this.cache.SetObjectAsync(DealerCache.Key, fetchedDealers);
        }

        private async Task<Dealer> GetSingleAndCache(string id)
        {
            var cachedValue = this.cache.GetObject<List<Dealer>>(DealerCache.Key);

            var single = this.FetchSingle(id);

            if (single != null)
            {
                cachedValue.Add(single);

                await this.cache.SetObjectAsync(DealerCache.Key, cachedValue);
            }

            return single;
        }
    }
}
