namespace Light.Easy.Ds.Api
{
    using Easy.Domain.Shared.Infrastructure;
    using Easy.Domain.Shared.Interfaces;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Web;
    using Light.Easy.Ds.Api.Messaging.Sagas;
    using Light.Easy.Ds.BusinessLogic;
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using Light.Easy.Ds.Domain.Constants;
    using Light.Easy.Ds.Domain.Settings;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using MongoDB.Bson.Serialization;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Domain.Shared.Models.Pdfs;
    using Light.Easy.Booking.BusinessLogic;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
            : base(configuration, env)
        {
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services);

            services
                .Configure<DsSettings>(this.configuration.GetSection(nameof(DsSettings)))
                .Configure<DsBackupsSettings>(this.configuration.GetSection(nameof(DsBackupsSettings)));

            services
                .AddSingleton<BsonClassMap<SignState>, SignStateClassMap>()
                .AddScoped<IQrCodeGeneratorService, QrCodeGeneratorService>()
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<ISignerService, SignerService>()
                .AddScoped<IPDFService, PDFService>()
                .AddScoped<IOrderService, OrderService>()
                .AddScoped<IEasyHelperService, EasyHelperService>()
                .AddSingleton<IBrandApiService, BrandApiService>()
                .AddSingleton<ICallbackService, CallbackService>()
                .AddScoped<IDigitalSignArchiveRepository, DigitalSignArchiveRepository>()
                .AddSqlServerDb<BookingDbContext, BookingDbContext>()
                .Configure<ValidatePdfCriteria>(this.configuration.GetSection(nameof(ValidatePdfCriteria)));
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
