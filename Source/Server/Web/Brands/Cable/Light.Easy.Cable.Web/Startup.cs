namespace Light.Easy.Cable.Web
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Web.Messaging;
    using Light.Easy.Domain.Web;
    using Light.Easy.Store.Web;
    using Light.Easy.Cable.BusinessLogic;
    using Light.Easy.Cable.BusinessLogic.Profiles;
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
                typeof(AvailabilityCableRequestConsumer)
            },
            definitions: new[]
            {
                (typeof(CableCacheCleanConsumer), typeof(CableCacheCleanConsumerDefinition))
            },
            profileAssemblyMarkerTypes: typeof(AvailabilityProfile));


            services.AddSingleton<IPortfolioService, PortfolioService>();

            services.AddSingleton<ICableService, CableBrandService>();
            services.AddSingleton<IBrandContainerService, CableBrandService>();

            services.AddSingleton<IBrandApiService, BrandApiService>();
            services.AddSingleton<IStoreWebService, StoreWebService>();
        }
    }
}
