namespace Light.Easy.Web.IO.Api
{
    using Domain.Models;
    using Domain.PDF;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Web.IO.Abstractions;
    using Light.Easy.Web.IO.BusinessLogic;
    using Light.Easy.Web.IO.DataAccess;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http.Features;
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
            var a = this.configuration.GetSection(nameof(ValidatePdfCriteria)).Value;

            services
                .AddSqlServerDb<IoDbContext, IoDbContext>()
                .AddScoped<ITemoService, TemoService>()
                .AddScoped<IPDFService, PDFService>()
                .AddScoped<IExchangeService, ExchangeService>()
                .Configure<FormOptions>(options =>
                {
                    options.MultipartBodyLengthLimit = 104857600; // 100 MB limit for uploaded files
                })
                .Configure<ValidatePdfCriteria>(this.configuration.GetSection(nameof(ValidatePdfCriteria)));
        }
    }
}