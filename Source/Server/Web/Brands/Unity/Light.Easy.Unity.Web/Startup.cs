namespace Light.Easy.Unity.Web
{
    using Light.Easy.Unity.Domain;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Light.Easy.Domain.Web;
    using Light.Easy.Unity.BusinessLogic.Abstractions;
    using Light.Easy.Unity.BusinessLogic;
    using Light.Easy.Unity.Web.Messaging;
    using Light.Easy.Unity.BusinessLogic.Profiles;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
        {
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<UnitySettings>(this.configuration.GetSection(nameof(UnitySettings)));

            this.ConfigureServicesBase(services, new[] {
                    typeof(AvailabilityUnityRequestConsumer),
                    }, profileAssemblyMarkerTypes:
                    typeof(AvailabilityProfile),
                    definitions: new[]
                    {
                        (typeof(UnityCacheCleanConsumer), typeof(UnityCacheCleanConsumerDefinition))
                    });

            services.AddScoped<IAvailabilityService, UnityService>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
