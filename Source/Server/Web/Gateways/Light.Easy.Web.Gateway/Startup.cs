namespace Light.Easy.Web.Gateway
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using System;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration,
            IWebHostEnvironment env) : base(configuration, env)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            

            this.ConfigureServicesBase(services);
            services.AddScoped<IContractManager, ContractManagerService>();

            services.AddScoped<IContractManager, ContractManagerService>();

            Console.WriteLine($"Sys token: {EasyPrincipal.GetToken(EasyPrincipal.GetSystem())}");

            Console.WriteLine($"999-99 token: {EasyPrincipal.GetToken(EasyPrincipal.ForDemo())}");
        }
    }
}
