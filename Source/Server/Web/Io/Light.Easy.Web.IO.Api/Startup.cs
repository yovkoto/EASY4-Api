namespace Light.Easy.Web.IO.Api
{
    using Easy.Domain.Shared.Infrastructure;
    using Easy.Domain.Shared.Interfaces;
    using Easy.Domain.Shared.Models.Pdfs;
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

            services.Configure<SmppSettings>(this.configuration.GetSection(nameof(SmppSettings)), (binder) =>
            {
                binder.BindNonPublicProperties = true;
            });

            services
                .AddSingleton<ISmsService, SmsService>()
                .AddSqlServerDb<IoDbContext, IoDbContext>()
                .AddScoped<ITemoService, TemoService>()
                .AddScoped<IPDFService, PDFService>()
                .AddScoped<IExchangeService, ExchangeService>()
                .Configure<ValidatePdfCriteria>(this.configuration.GetSection(nameof(ValidatePdfCriteria)))
                .Configure<FormOptions>(options =>
                {
                    options.MultipartBodyLengthLimit = 104857600; // 100 MB limit for uploaded files
                });
        }
    }
}