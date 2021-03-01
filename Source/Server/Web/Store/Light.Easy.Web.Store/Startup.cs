namespace Light.Easy.Web.Store
{
    using Light.Easy.Domain.Infrastructure;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.State;
    using Light.Easy.Domain.Web;
    using Light.Easy.Web.Store.Consumers.Listener;
    using Light.Easy.Web.Store.Consumers.Schedule;
    using MassTransit.Saga;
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
            this.ConfigureServicesBase(services, null, new List<Type>() { 
                typeof(PortfolioStateMachine)
            });

            services.AddSingleton<ISagaRepository<PortfolioBusRequest>, InMemorySagaRepository<PortfolioBusRequest>>();
        }
    }
}
