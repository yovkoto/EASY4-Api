namespace Light.Trustlight.Web.Log
{
    using System;
    using System.Linq;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.BusinessLogic;
    using Light.Easy.Web.Log.BusinessLogic.Profiles;
    using Light.Easy.Web.Log.DataAccess;
    using Light.Easy.Web.Log.Domain.ElasticSearch;
    using Light.Easy.Web.Log.Hubs;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Nest;
    using static Light.Easy.Domain.Common.Constants;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
            : base(configuration, env)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);

            app.UseEndpoints(builder =>
            {
                builder.MapHub<MonitoringHub>("/hubs/monitoring").RequireCors("CorsPolicy");
            });
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services, profileAssemblyMarkerTypes: typeof(LogProfile));

            services
                .AddSqlServerDb<LogDbContext, LogDbContext>()
                .AddScoped<ILogWebRequestRepository, LogWebRequestRepository>()
                .AddScoped<ILogJournalService, LogJournalRepository>()
                .AddScoped<IBusMessageRepository, BusMessageRepository>()
                .AddScoped<ISendMessageLogRepository, SendMessageLogRepository>()
                .AddScoped<IMonitoringRepository, MonitoringRepository>()
                .AddScoped<IMonitoringService, MonitoringService>()
                .AddSingleton<IElasticClient>(sp =>
                {
                    IConfiguration configuration = sp.GetRequiredService<IConfiguration>();
                    ElasticsearchSettings elasticsearchSettings = configuration.GetSection("Elasticsearch").Get<ElasticsearchSettings>();

                    ConnectionSettings settings = new ConnectionSettings(new Uri(elasticsearchSettings.Uri))
                        .DefaultIndex(KibanaIndexPatterns.Logstatsh)
                        .ServerCertificateValidationCallback((sender, certificate, chain, sslPolicyErrors) => true)
                        .BasicAuthentication(elasticsearchSettings.Username, elasticsearchSettings.Password);
                    return new ElasticClient(settings);
                });

            services.AddSignalR();

            services.AddCors(options => options.AddPolicy("CorsPolicy", builder =>
            {
                builder.AllowAnyHeader()
                        .AllowAnyMethod()
                        .SetIsOriginAllowed((host) => true)
                        .AllowCredentials();
            }));
        }
    }
}
