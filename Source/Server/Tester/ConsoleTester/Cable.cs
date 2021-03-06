namespace ConsoleTester
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Cable.BusinessLogic;
    using Microsoft.Extensions.Caching.StackExchangeRedis;
    using StackExchange.Redis;

    public class CableTester : TesterBase
    {
        public CableTester() : base("cable") { }

        public override async Task Run()
        {
            var cache = new Cache(new RedisCache(new RedisCacheOptions()
            {
                ConfigurationOptions = new ConfigurationOptions()
                {
                    AbortOnConnectFail = false,
                    SyncTimeout = 3000,
                    EndPoints = { { ContainerContext.Current.Configuration.Global.Cache.connection.url } }
                }
            }
            ));

            CableBrandService brand = new CableBrandService(new BrandApiService(null), new StoreWebService(), cache);

            var op = new OperationContext()
            {
                principal = EasyPrincipal.ForDemo()
            };

            var portfolio = await brand.GetPortfolioAsync(op);

            op.model = new Address()
            {
                zip = "66113",
                street = "Schillstr.",
                nr = "3",
                city = "Saarbrücken"
            };

            var address = brand.GetAddress(op);
        }
    }
}
