namespace Light.Easy.Web.Store
{
    using Light.Easy.Domain.Infrastructure;
    using Light.Easy.Domain.Messaging.State.Brand;
    using Light.Easy.Domain.Messaging.State.Listener;
    using Light.Easy.Domain.Messaging.State.Schedule;
    using MassTransit.Saga;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration) : base(configuration)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {

            //services.AddSingleton<ISagaRepository<Brand>, InMemorySagaRepository<Brand>>();
            services.AddSingleton<ISagaRepository<BrandRequestListener>, InMemorySagaRepository<BrandRequestListener>>();
            services.AddSingleton<ISagaRepository<ScheduleBrandRequest>, InMemorySagaRepository<ScheduleBrandRequest>>();


            services
                .AddMessaging(
                configuration: default,
                stateMachines: new[]
                {
                    typeof(BrandRequestListenerStateMachine),
                    //typeof(BrandStateMachine),
                    typeof(ScheduleBrandRequestStateMachine)
                }
                ).AddControllers();

            //this.ConfigureServicesBase(services);
        }
    }
}
