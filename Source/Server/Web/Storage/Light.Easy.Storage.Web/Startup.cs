namespace Light.Easy.Storage.Web
{
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Core.Storage.Azure.BusinessLogic;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Domain.Web;
    using Light.Easy.Storage.BusinessLogic;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    using Light.Easy.Domain.Web.Extensions;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
        {
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<BlobStorageSettings>(this.configuration.GetSection(nameof(BlobStorageSettings)));

            this.ConfigureServicesBase(services, new Type[] { typeof(BlobFileUploadRequestConsumer), typeof(BlobFileDownloadRequestConsumer) }); // TODO KYCI

            services.AddScoped<IStorageService, StorageService>();

            services.AddSqlServerDb<BookingDbContext, BookingDbContext>();

            services.AddScoped<IBookingRepository, BookingRepository>();

            services.AddScoped<IDocumentRepository, DocumentRepository>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
