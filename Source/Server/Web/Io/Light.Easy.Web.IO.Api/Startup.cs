namespace Light.Easy.Web.IO.Api
{
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Web.IO.Abstractions;
    using Light.Easy.Web.IO.BusinessLogic;
    using Light.Easy.Web.IO.DataAccess;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
            : base(configuration, env)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services);

            services
                .AddSqlServerDb<IoDbContext, IoDbContext>()
                .AddScoped<ITemoService, TemoService>()
                .AddScoped<IExchangeService, ExchangeService>();
        }
    }
}