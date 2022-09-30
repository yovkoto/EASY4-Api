using Light.Easy.Domain.Data.DTO.Base;
using Light.Easy.Domain.Web;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Reflection;
using Light.Easy.Web.Am.DataAccess;
using Light.Easy.Domain.Web.Extensions;
using Light.Easy.Web.Am.Abstractions;
using Light.Easy.Web.Am.BusinessLogic;

namespace Light.Easy.Web.AM.Api
{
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
            this.ConfigureServicesBase(services);

            services
                .AddSqlServerDb<AmDbContext, AmDbContext>()
                .AddAutoMapperProfile(typeof(IDeletableEntity).GetTypeInfo().Assembly)
                .AddScoped<IAccountService, AccountService>()
                .AddScoped<IAccountRepository, AccountRepository>();
        }
    }
}
