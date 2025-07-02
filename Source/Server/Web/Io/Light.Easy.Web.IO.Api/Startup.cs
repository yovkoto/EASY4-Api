namespace Light.Easy.Web.IO.Api
{
    using Light.Easy.Domain.Shared.Infrastructure;
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.Models.Pdfs;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Web.IO.Abstractions;
    using Light.Easy.Web.IO.Abstractions.Services;
    using Light.Easy.Web.IO.BusinessLogic;
    using Light.Easy.Web.IO.DataAccess;
    using Light.Easy.Web.IO.Domain.Config;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http.Features;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public class Startup(IConfiguration configuration, IWebHostEnvironment env) : EasyStartupBase(configuration, env)
    {
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services);

            services
                .AddSqlServerDb<IoDbContext, IoDbContext>()
                .AddScoped<ITemoService, TemoService>()
                .AddScoped<IPDFService, PDFService>()
                .AddScoped<IExchangeService, ExchangeService>()
                .AddSingleton<ISmsFacade, SmsFacade>()
                .Configure<ValidatePdfCriteria>(this.configuration.GetSection(nameof(ValidatePdfCriteria)))
                .Configure<SmppSettings>(this.configuration.GetSection(nameof(SmppSettings)), (binder) =>
                {
                    binder.BindNonPublicProperties = true;
                })
                .Configure<FormOptions>(options =>
                {
                    options.MultipartBodyLengthLimit = 104857600; // 100 MB limit for uploaded files
                });
        }
    }
}