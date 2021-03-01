namespace Light.Easy.Products.Gateway
{
    using Domain.Infrastructure;
    using Light.Easy.Products.Gateway.StateMachines.Brand;
    using Light.Easy.Products.Gateway.StateMachines.Listener;
    using Light.Easy.Products.Gateway.StateMachines.Schedule;
    using MassTransit.Saga;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Refit;
    using Services;
    using System;

    public class Startup
    {
        public Startup(IConfiguration configuration)
            => this.Configuration = configuration;

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            var serviceEndpoints = this.Configuration
                .GetSection(nameof(ServiceEndpoints))
                .Get<ServiceEndpoints>(config => config.BindNonPublicProperties = true);

            services.AddSingleton<ISagaRepository<Brand>, InMemorySagaRepository<Brand>>();
            services.AddSingleton<ISagaRepository<BrandRequestListener>, InMemorySagaRepository<BrandRequestListener>>();
            services.AddSingleton<ISagaRepository<ScheduleBrandRequest>, InMemorySagaRepository<ScheduleBrandRequest>>();

            services
                .AddMessaging(
                configuration: this.Configuration,
                    stateMachines: new[]
                    {
                        typeof(BrandRequestListenerStateMachine),
                        typeof(BrandStateMachine),
                        typeof(ScheduleBrandRequestStateMachine)
                    }
                )
                .AddControllers();

            services.AddRefitClient<IBrandService>()
                .ConfigureHttpClient((service, client) =>
                {
                    client.BaseAddress = new Uri(serviceEndpoints.Brand);
                });

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
