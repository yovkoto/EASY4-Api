namespace Light.Easy.Epos.Web
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Model;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using MongoDB.Bson.Serialization;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
            : base(configuration, env)
        {
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services);

            services.Configure<EposSettings>(this.configuration.GetSection(nameof(EposSettings)));

            services
                .AddScoped<IEposClientService, EposClientService>()
                .AddScoped<IEposCacheService, EposCacheService>()
                .AddScoped<IEposLegacyService, EposLegacyService>()
                .AddSingleton<EposContext, EposContext>()
                .AddTransient<EposContextConfig, EposContextConfig>()
                .AddSingleton<IMongoService, MongoService>()
                .AddSingleton<BsonClassMap<EposState>, EposStateClassMap>()
                .AddHostedService<EposTimerService>()
                .AddHostedService<Messaging.Consumers.EposCheckHostedService>()
                .AddHostedService<EposReportingService>()
                .AddHealthChecks().AddCheck<EposHealthCheck>("epos-health-check");
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
