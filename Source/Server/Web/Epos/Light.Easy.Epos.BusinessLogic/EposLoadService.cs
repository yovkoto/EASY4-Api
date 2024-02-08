namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class EposLoadService
    {
        private const string DictKey = "epos-load";
        private readonly ICache cache;

        public EposLoadService(ICache cache)
        {
            this.cache = cache;
            for (int i = 0; i < 6; i++)
            {
                cache.HashSetAsync(DictKey, $"easy4-epos-{i}", 0).Wait();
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
