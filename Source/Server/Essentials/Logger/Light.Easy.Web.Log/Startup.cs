using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Light.Easy.Domain.Web;
using Light.Easy.Web.Log.Abstractions;
using Light.Easy.Web.Log.BusinessLogic;
using Light.Easy.Web.Log.DataAccess;
using Light.Easy.Web.Log.Messaging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Light.Easy.Domain.Infrastructure;

namespace Light.Trustlight.Web.Log
{
    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration) : base(configuration)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services, new List<Type> {
                typeof(LogWebRequestConsumer)
            });

            services
                .AddWebService<LogDbContext>(this.Configuration)
                .AddScoped<ILogWebRequestService, LogWebRequestRepository>();
        }
    }
}
