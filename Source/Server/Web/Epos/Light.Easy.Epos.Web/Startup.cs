namespace Light.Easy.Epos.Web
{
    using Light.Easy.Domain.Web;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Web.Messaging;
    using MassTransit.Saga;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using System;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
        {
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<EposSettings>(this.configuration.GetSection(nameof(EposSettings)));

            this.ConfigureServicesBase(services, new Type[] { 
                    typeof(EposRequestConsumer), 
                    typeof(EposCheckResponseConsumer), 
                    typeof(SaveToFtpConsumer) }, 
                new Type[] { typeof(EposStateMachine) });

            services.AddScoped<IEposClientService, EposClientService>();
            services.AddSingleton<ISagaRepository<EposState>, InMemorySagaRepository<EposState>>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
