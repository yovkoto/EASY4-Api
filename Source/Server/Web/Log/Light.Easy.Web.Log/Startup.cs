namespace Light.Trustlight.Web.Log
{
    using Light.Easy.Domain.Web;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.DataAccess;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Web.Log.BusinessLogic.Profiles;
    using Light.Easy.Web.Log.Domain;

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
            this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: typeof(LogProfile));

            services
                .Configure<LogSettings>(this.configuration.GetSection(nameof(LogSettings)))
                .AddSqlServerDb<LogDbContext, LogDbContext>()
                .AddScoped<ILogWebRequestRepository, LogWebRequestRepository>()
                .AddScoped<ILogJournalService, LogJournalRepository>()
                .AddScoped<IBusMessageRepository, BusMessageRepository>()
                .AddScoped<ISendMessageLogRepository, SendMessageLogRepository>();
        }
    }
}
