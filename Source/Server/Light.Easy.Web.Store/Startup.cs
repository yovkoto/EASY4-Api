namespace Light.Easy.Web.Store
{
    using Light.Easy.Domain.Infrastructure;
<<<<<<< HEAD
=======
    using Light.Easy.Web.Store.Consumers.Listener;
    using Light.Easy.Web.Store.Consumers.Schedule;
    using MassTransit.Saga;
>>>>>>> 29cc605e94c4da19b1d2b90586f779450cea4f54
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
            this.ConfigureServicesBase(services);
        }
    }
}
