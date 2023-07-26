namespace Light.Easy.Booking.BusinessLogic
{
    using Light.Easy.Booking.Domain;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Microsoft.Extensions.Configuration;
    using MongoDB.Driver;
    using Light.Easy.Booking.DataAccess.Abstractions;

    public class BasketSupportCache : ICacheable, IBasketSupportCache
    {
        private readonly ICache cache;
        private readonly IMongoService mongoService;
        private readonly IConfiguration configuration;

        public BasketSupportCache(ICache cache, IMongoService service, IConfiguration configuration)
        {
            this.cache = cache;
            this.mongoService = service;
            this.configuration = configuration;
        }

        public string Key => "BasketSupportCache";

        public async Task SetCachedData(List<MongoProductEntity> products)
        {
            var mongoConnectionString = this.configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");

            foreach (var product in products)
            {
                var fromCache = await this.cache.HashGetAsync<MongoProductEntity>(this.Key, product.Key);

                if (fromCache == null)
                {
                    await this.cache.HashSetAsync(Key, product.Key, product);
                    await this.mongoService
                        .SaveProductToMongo(mongoConnectionString,
                    product);
                }
                else if (fromCache.Brand != product.Brand)
                {
                    await this.cache.HashSetAsync(Key, product.Key, product);
                    await this.mongoService
                        .SaveProductToMongo(mongoConnectionString,
                    product);
                }
                else if (fromCache.OsfKey != product.OsfKey)
                {
                    await this.cache.HashSetAsync(this.Key, product.Key, product);
                }
            }
        }
    }
}
