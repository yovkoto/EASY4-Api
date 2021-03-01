namespace Light.Easy.Web.Vf
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Infrastructure;
    using Light.Easy.Domain.Web;
    using Light.Easy.Store.DataAccess.Abstractions;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Vf.BusinessLogic;
    using Light.Easy.Web.Vf.Messaging;
    using MassTransit;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    using System.Collections.Generic;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration) : base(configuration)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services, new List<Type> {
                typeof(PortfolioRequestConsumerInner)
            });

            services.AddSingleton<IPortfolioService, PortfolioService>();
            services.AddSingleton<IStoreWebService, StoreWebService>();
        }
    }
}
