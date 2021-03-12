namespace Light.Easy.Web.Store
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Web;
    using Light.Easy.Web.Log.DataAccess;
    using MassTransit.Saga;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Light.Easy.Domain.Infrastructure;
    using Microsoft.EntityFrameworkCore;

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
            this.ConfigureServicesBase(services, null, new List<Type>() {
                typeof(PortfolioStateMachine)
            });

            services.AddDbContext<BookingDbContext>(options => options.UseSqlServer("booking"));

            services.AddSingleton<ISagaRepository<PortfolioBusRequest>, InMemorySagaRepository<PortfolioBusRequest>>();
        }
    }
}
