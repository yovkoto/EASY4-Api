namespace Light.Easy.Web.Cable
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Web;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Cable.BusinessLogic;
    using Light.Easy.Web.Cable.Messaging;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services, new List<Type> {
                typeof(PortfolioRequestConsumerInner),
            },
            definitions: new[]
            {
                (typeof(CableCacheCleanConsumer), typeof(CableCacheCleanConsumerDefinition))
            });

            services.AddSingleton<IPortfolioService, PortfolioService>();

            services.AddSingleton<IBrandContainerService, CableBrandService>();
            services.AddSingleton<IBrandApiService, BrandApiService>();
            services.AddSingleton<IStoreWebService, StoreWebService>();
            services.AddSingleton<ICache, Cache>();
        }
    }
}
