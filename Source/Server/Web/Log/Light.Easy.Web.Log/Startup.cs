namespace Light.Trustlight.Web.Log
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Web;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.BusinessLogic;
    using Light.Easy.Web.Log.DataAccess;
    using Light.Easy.Web.Log.Messaging;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Web.Log.BusinessLogic.Profiles;

    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services, new List<Type> {
                typeof(LogWebRequestConsumer),
                typeof(LogJournalConsumer),
                typeof(ForwardMessageConsumer)
            },
            profileAssemblyMarkerTypes: typeof(LogProfile));

            services
                .AddSqlServerDb<LogDbContext, LogDbContext>()
                .AddScoped<ILogWebRequestService, LogWebRequestRepository>()
                .AddScoped<ILogJournalService, LogJournalRepository>()
                .AddScoped<IBusMessageRepository, BusMessageRepository>();
        }
    }
}
