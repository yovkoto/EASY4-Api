namespace Light.Easy.EposParser.Web
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Web;
    using Light.Easy.EposParser.BusinessLogic;
    using Light.Easy.EposParser.BusinessLogic.Abstractions;
    using Light.Easy.EposParser.Domain.Configuration;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) 
            : base(configuration, env)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services);

            services.Configure<ParserSettings>(this.configuration.GetSection(nameof(ParserSettings)));

            services
                .AddScoped<IParserService, ParserService>();
        }
    }
}
