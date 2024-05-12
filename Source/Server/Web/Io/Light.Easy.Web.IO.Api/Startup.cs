namespace Light.Easy.Web.IO.Api
{
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Web.IO.Abstractions;
    using Light.Easy.Web.IO.Abstractions.Services;
    using Light.Easy.Web.IO.BusinessLogic;
    using Light.Easy.Web.IO.DataAccess;
    using Light.Easy.Web.IO.Domain.Config;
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

            services.Configure<SmppSettings>(this.configuration.GetSection(nameof(SmppSettings)), (binder) =>
            {
                binder.BindNonPublicProperties = true;
            });

            services
                .AddSingleton<ISmsService, SmsService>()
                .AddSqlServerDb<IoDbContext, IoDbContext>()
                .AddScoped<ITemoService, TemoService>()
                .AddScoped<IExchangeService, ExchangeService>();
        }
    }
}