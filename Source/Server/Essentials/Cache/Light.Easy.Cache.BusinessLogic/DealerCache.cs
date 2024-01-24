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

        public string Key
        {
            get { return $"cache:dealers:".GlobalClean(); }
        }

        public DealerCache(ICache cache)
        {
            this.cache = cache;
        }

        public async Task<List<Dealer>> CacheDealers()
        {
            var cachedValue = this.cache.GetObject<List<Dealer>>(this.Key);

            if (cachedValue == null || cachedValue.Count == 0)
            {
                cachedValue = this.FetchDealersFromDataSource();
                await this.cache.SetObjectAsync(this.Key, cachedValue);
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

        public Dealer GetDealer(string id)
        {
            var dealers = this.CacheDealers();

            Dealer dealer = dealers.Result.Where(d => d.Id == id).FirstOrDefault();

            return dealer;
        }

        public async void ResetDealersCache()
        {
            if (this.cache.GetObject<List<Dealer>>(this.Key) != null)
            {
                await this.cache.RemoveAsync(this.Key);
            }

            List<Dealer> fetchedDealers = this.FetchDealersFromDataSource();
            await this.cache.SetObjectAsync(this.Key, fetchedDealers);
        }
    }
}
