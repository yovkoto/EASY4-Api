namespace Light.Easy.Storage.Web
{
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Core.Storage.Azure.BusinessLogic;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Domain.Web;
    using Light.Easy.Domain.Web.Extensions;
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

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services);

            services.Configure<BlobStorageSettings>(this.configuration.GetSection(nameof(BlobStorageSettings)));
            services.Configure<BlobLockedStorageSettings>(this.configuration.GetSection(nameof(BlobLockedStorageSettings)));
            services.Configure<BlobStorageArchiveSettings>(this.configuration.GetSection(nameof(BlobStorageArchiveSettings)));

            services.AddSqlServerDb<BookingDbContext, BookingDbContext>();

            services
                .AddScoped<IStorageServiceFactory, StorageServiceFactory>()
                .AddScoped<IStorageService, StorageService>()
                .AddScoped<IStorageArchiveService, StorageArchiveService>()
                .AddScoped<IStorageLockedService, StorageLockedService>()
                .AddScoped<IBookingRepository, BookingRepository>()
                .AddScoped<IDocumentRepository, DocumentRepository>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
