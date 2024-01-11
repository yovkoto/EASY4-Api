namespace Light.Easy.Dsl.Web
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Messaging.Tools;
    using Light.Easy.Domain.Web;
    using Light.Easy.Dsl.BusinessLogic;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Dsl.Web.Messaging.Consumers;
    using Light.Easy.Store.Web;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using static Light.Easy.Domain.Common.Constants;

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

            services
                .AddScoped<IDslService, DslService>()
                .AddScoped<IBrandApiService, BrandApiService>()
                .AddScoped<IStoreWebService, StoreWebService>();

            MessagePool.RegisterEndpoint(new MessageEndpoint() { Id = MessagePools.Availability, Container = ContainerContext.Current.Configuration.AppKey, Url = "queue:" + typeof(AvailabilityRequestConsumer).FullName });
        }
    }
}
