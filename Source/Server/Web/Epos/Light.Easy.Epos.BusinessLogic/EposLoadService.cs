namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;

    public class EposLoadService
    {
        private const string DictKey = "epos-load";
        private readonly ICache cache;

        public EposLoadService(ICache cache)
        {
            this.cache = cache;
            var allEposClients = this.AllKeyValues().Result;

            if (allEposClients.All(x => x.Key != Environment.MachineName))
            {
                cache.HashSetAsync(DictKey, Environment.MachineName, 0).Wait();
            }
        }

        public async Task SetKeyValue(string key, int value)
        {
            await cache.HashSetAsync(DictKey, key, value);
        }

        public async Task<KeyValuePair<string, int>> KeyValue(string key)
        {
            return await cache.HashGetAsync<KeyValuePair<string, int>>(DictKey, key);
        }

        public async Task IncrementKeyValue(string key)
        {
            await cache.HashIncrementAsync(DictKey, key, 1);
        }

        public async Task DecrementKeyValue(string key)
        {
            await cache.HashIncrementAsync(DictKey, key, -1);
        }

        public async Task<KeyValuePair<string, int>> GetEposClientWithLeastLoad()
        {
            IDictionary<string, int> eposClientsLoad = await AllKeyValues();
            return eposClientsLoad.OrderBy(x => x.Value).First();
        }

        private async Task<IDictionary<string, int>> AllKeyValues()
        {
            return await cache.HashGetAllAsync<int>(DictKey);
        }
    }
}
