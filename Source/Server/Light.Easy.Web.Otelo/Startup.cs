namespace Light.Easy.Web.Otelo
{
    using Light.Easy.Domain.Infrastructure;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.Messaging;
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
                typeof(PortfolioRequestConsumer)
            });

            services.AddSingleton<IStoreWebService, StoreWebService>();
        }
    }
}
