namespace Light.Easy.Booking.BusinessLogic
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.Extensions.Configuration;
    using MongoDB.Driver;
    using static Light.Easy.Domain.Common.Constants;

    public class CmSupportCache : ICacheable, ICmSupportCache
    {
        private readonly ICache cache;
        private readonly IMongoService mongoService;
        private readonly IConfiguration configuration;

        public CmSupportCache(ICache cache, IMongoService service, IConfiguration configuration)
        {
            this.cache = cache;

            this.mongoService = service;

            this.configuration = configuration;

            //this.Init().Wait();
        }

        public static CmSupportCache CreateInstance(ICache cache, IMongoService service, IConfiguration configuration)
        {
            return new CmSupportCache(cache, service, configuration);
        }

        public async Task Process(ProcessDTO process)
        {
            /*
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
            */
        }

        public string Key => $"{Essential.Key}:cmsupport";

        /*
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
            try
            {
                var data = await this.mongoService.GetAsync<CmSupportEntity>();

                await this.cache.HashSetAsync(this.Key, data.ToDictionary(k => k.HashKey, v => v));
            }
            catch (Exception e)
            {
            }
        }

        async Task Check(CmSupportEntity item)
        {
            var fromCache = await this.cache.HashGetAsync<CmSupportEntity>(this.Key, item.HashKey);
            var colleciton = await this.mongoService.GetCollectionAsync<CmSupportEntity>();

            if (fromCache == null)
            {
                // Entity not found in cache, add it and insert into the database
                await this.cache.HashSetAsync(this.Key, item.HashKey, item);
                await this.mongoService.AddAsync<CmSupportEntity>(item);
            }
            else if (fromCache.OsfKey != item.OsfKey)
            {
                // If the osfKey is changed we update it in mongo and add it in cache
                await this.cache.HashSetAsync(this.Key, item.HashKey, item);

                var filter = Builders<CmSupportEntity>.Filter.And(
                   Builders<CmSupportEntity>.Filter.Eq(x => x.Key, item.Key),
                   Builders<CmSupportEntity>.Filter.Eq(x => x.Brand, item.Brand)
               );
                var updateOsfKey = Builders<CmSupportEntity>.Update.Set("_osfKey", item.OsfKey);

                colleciton.UpdateOne(filter, updateOsfKey);
            }
        }
        */
    }
}
