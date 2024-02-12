namespace Light.Easy.Epos.Web
{
    using Light.Easy.Domain.Web;
    using BusinessLogic;
    using BusinessLogic.Abstractions;
    using Domain.Configuration;
    using Domain.Model;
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
            ConfigureServicesBase(services);

            services.Configure<EposSettings>(configuration.GetSection(nameof(EposSettings)));

            services.AddScoped<IEposClientService, EposClientService>()
                .AddScoped<IEposCacheService, EposCacheService>()
                .AddScoped<IEposLoadService, EposLoadService>()
                .AddScoped<IEposService, EposService>()
                .AddSingleton<BsonClassMap<EposState>, EposStateClassMap>()
                .AddHostedService<Messaging.Consumers.EposCheckHostedService>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            ConfigureBase(app, env);
        }
    }
}
