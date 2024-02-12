namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.BusinessLogic.Abstractions;

    public class EposLoadService : IEposLoadService
    {
        private const string DictKey = "epos-load";
        private readonly ICache cache;

        public EposLoadService(ICache cache)
        {
            this.cache = cache;
            this.InitializeAsync().ConfigureAwait(false);
        }

        private async Task InitializeAsync()
        {
            var allEposClients = await this.AllKeyValues();

            if (allEposClients.All(x => x.Key != Environment.MachineName))
            {
                await this.cache.HashSetAsync(DictKey, Environment.MachineName, 0);
            }
        }

        public async Task SetKeyValue(string key, int value) => await this.cache.HashSetAsync(DictKey, key, value);

        public async Task<KeyValuePair<string, int>> KeyValue(string key) => await this.cache.HashGetAsync<KeyValuePair<string, int>>(DictKey, key);

        public async Task IncrementKeyValue(string key) => await this.cache.HashIncrementAsync(DictKey, key, 1);

        public async Task DecrementKeyValue(string key) => await this.cache.HashIncrementAsync(DictKey, key, -1);

        public async Task<KeyValuePair<string, int>> GetEposClientWithLeastLoad()
        {
            IDictionary<string, int> eposClientsLoad = await this.AllKeyValues();
            return eposClientsLoad.OrderBy(x => x.Value).First();
        }

        public async Task<KeyValuePair<string, int>> CheckEachEposClient(string orderId)
        {
            IDictionary<string, int> allClients = await this.AllKeyValues();
            foreach (KeyValuePair<string, int> client in allClients)
            {
                string key = $"{client.Key}:requests:{orderId}";
                string endpointName = await this.cache.GetObjectAsync<string>(key);
                if (endpointName != null)
                {
                    return client;
                }
            }

            return default;
        }

        private async Task<IDictionary<string, int>> AllKeyValues() => await cache.HashGetAllAsync<int>(DictKey);
    }
}
