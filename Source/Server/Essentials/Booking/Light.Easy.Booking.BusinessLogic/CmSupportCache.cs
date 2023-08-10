namespace Light.Easy.Booking.BusinessLogic
{
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.Extensions.Configuration;
    using static Light.Easy.Domain.Common.Constants;

    public class CmSupportCache : ICacheable, ICmSupportCache
    {
        private readonly ICache cache;
        private readonly IMongoService mongoService;
        private readonly IConfiguration configuration;

        private readonly string mongoConnectionString;

        public CmSupportCache(ICache cache, IMongoService service, IConfiguration configuration)
        {
            this.cache = cache;
            this.mongoService = service;
            this.configuration = configuration;

            this.mongoConnectionString = this.configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");

            this.Init().Wait();
        }

        public static CmSupportCache CreateInstance(ICache cache, IMongoService service, IConfiguration configuration)
        {
            return new CmSupportCache(cache, service, configuration);
        }

        public async Task Process(ProcessDTO process)
        {
            if (process == null || process.Orders == null)
            {
                return;
            }

            foreach (var o in process.Orders)
            {
                if (o.BrandId == BrandKeys.Cable || o.BrandId == BrandKeys.Unity)
                {
                    if (o.Selection != null)
                    {
                        var ids = Tree.GetIdsWithOsf(o.Selection);

                        if (ids == null)
                        {
                            continue;
                        }

                        foreach (var s in ids)
                        {
                            await this.Check(new CmSupportEntity()
                            {
                                Key = s.Key,
                                Brand = o.BrandId,
                                OsfKey = s.Value
                            });
                        }
                    }
                }
            }
        }

        public string Key => $"{Essential.Key}:cmsupport";

        public async Task Init()
        {
            long length = await this.cache.HashLengthAsync(this.Key);

            if (length == 0)
            {
                await this.Refresh();
            }
        }

        private async Task Refresh()
        {
            var data = await this.mongoService.GetEntities<CmSupportEntity>(this.mongoConnectionString);

            await this.cache.HashSetAsync(this.Key, data.ToDictionary(k => k.HashKey, v => v));
        }

        async Task Check(CmSupportEntity item)
        {
            var fromCache = await this.cache.HashGetAsync<CmSupportEntity>(this.Key, item.HashKey);

            if (fromCache == null)
            {
                await this.cache.HashSetAsync(this.Key, item.HashKey, item);

                await this.mongoService.SaveEntity<CmSupportEntity>(this.mongoConnectionString, item);
            }
            else if (fromCache.OsfKey != item.OsfKey)
            {
                await this.cache.HashSetAsync(this.Key, item.HashKey, item);

                await this.mongoService.SaveEntity(this.mongoConnectionString, item);
            }
        }
    }
}
