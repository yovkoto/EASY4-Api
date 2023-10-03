namespace Light.Easy.DigitalSigner.Api
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
   
    using Light.Easy.DigitalSigner.Api.Messaging.Sagas;
    using Light.Easy.DigitalSigner.BusinessLogic;
    using Light.Easy.DigitalSigner.BusinessLogic.Abstractions;
    using Light.Easy.DigitalSigner.Domain.Model;
    using Light.Easy.DigitalSigner.Domain.Settings;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Web;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using MongoDB.Bson.Serialization;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
            : base(configuration, env)
        {
        }

        public void ConfigureServices(IServiceCollection services)
        {
            var a = new Archive() { SessionId = "aaa" };

            var s = JsonObject.ToString(a.GetProperties());

            var aa = JsonObject.Parse(s);

            this.ConfigureServicesBase(services);

            services.Configure<DigitalSignerSettings>(this.configuration.GetSection(nameof(DigitalSignerSettings)));

            services
                .AddSingleton<BsonClassMap<SignState>, SignStateClassMap>()
                .AddScoped<IQrCodeGeneratorService, QrCodeGeneratorService>()
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<ISignerService, SignerService>()
                .AddScoped<IEasyHelperService, EasyHelperService>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }
    }
}
