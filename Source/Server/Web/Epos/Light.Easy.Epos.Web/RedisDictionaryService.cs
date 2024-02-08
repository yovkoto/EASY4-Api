namespace Light.Easy.Epos.Web
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using StackExchange.Redis;

    public class RedisDictionaryService
    {
        private const string DictKey = "epos-load";
        private readonly ICache cache;

        public RedisDictionaryService(ICache cache)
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

        public async Task<int> GetKeyValue(string key)
        {
            RedisValue value = await cache.HashGetAsync<RedisValue>(DictKey, key);
            return (int)value;
        }

        public async Task IncrementKeyValue(string key)
        {
            await cache.HashIncrementAsync(DictKey, key, 1);
        }

        public async Task DecrementKeyValue(string key)
        {
            await cache.HashIncrementAsync(DictKey, key, -1);
        }

        public async Task<Dictionary<string, IDictionary<string, int>>> GetAllKeyValues()
        {
            return await cache.HashGetAllAsync<IDictionary<string, int>>(DictKey);
        }
    }
}
