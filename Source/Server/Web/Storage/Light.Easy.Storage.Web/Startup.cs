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

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<BlobStorageSettings>(this.configuration.GetSection(nameof(BlobStorageSettings)));

            this.ConfigureServicesBase(services, new Type[] { typeof(BlobConsumer), typeof(BlobFileDownloadRequestConsumer) });

            services.AddScoped<IStorageService, StorageService>();

            //services.AddSqlServerDb<BookingDbContext>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IDocumentRepository, DocumentRepository>();

            services.AddControllers();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
