using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Light.Easy.Domain.Infrastructure;
using Light.Easy.Web.Vf.Messaging;
using MassTransit;

namespace Light.Easy.Web.Vf
{
    public class Startup : EasyStartupBase
    {
        public Startup(IConfiguration configuration) : base(configuration)
        {
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            this.ConfigureBase(app, env);

            //this.services.AddMessaging(app, this.configuration, typeof(GetProductsConsumer));
        }

        public void ConfigureServices(IServiceCollection services)
        {
            this.ConfigureServicesBase(services, new List<Type> { 
                typeof(GetProductsConsumer)
            });
        }
    }
}
