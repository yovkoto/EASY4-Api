namespace Light.Easy.Epos.Web
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Model;
    using Light.Easy.Models.DTO.Booking;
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

            services.AddScoped<IEposClientService, EposClientService>()
                .AddScoped<IEposCacheService, EposCacheService>()
                .AddSingleton<BsonClassMap<EposState>, EposStateClassMap>()
                .AddHostedService<Messaging.Consumers.EposCheckHostedService>();

            if (!BsonClassMap.IsClassMapRegistered(typeof(OperationContext)))
            {
                BsonClassMap.RegisterClassMap<OperationContext>(cm =>
                {
                    cm.AutoMap();
                    cm.SetDiscriminator("OperationContext");
                });
            }

            if (!BsonClassMap.IsClassMapRegistered(typeof(ProcessDTO)))
            {
                BsonClassMap.RegisterClassMap<ProcessDTO>(cm =>
                {
                    cm.AutoMap();
                    cm.SetDiscriminator("ProcessDTO");
                });
            }
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
