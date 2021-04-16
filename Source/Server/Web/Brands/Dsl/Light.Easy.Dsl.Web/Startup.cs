namespace Light.Easy.Dsl.Web
{
    using Light.Easy.Domain.Web;
    using Light.Easy.Dsl.BusinessLogic;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Dsl.BusinessLogic.Profiles;
    using Light.Easy.Dsl.Domain;
    using Light.Easy.Dsl.Web.Messaging;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env) { }

        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<DslSettings>(this.configuration.GetSection(nameof(DslSettings)));

            this.ConfigureServicesBase(services,
                profileAssemblyMarkerTypes: typeof(AvailabilityProfile),
                consumers: new[] { typeof(AvailabilityDslRequestConsumer) },
                definitions: new[]
                {
                    (typeof(DslCacheCleanConsumer), typeof(DslCacheCleanConsumerDefinition))
                });

            services.AddScoped<IAvailabilityService, DslService>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
