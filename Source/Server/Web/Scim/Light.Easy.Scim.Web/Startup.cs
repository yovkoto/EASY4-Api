namespace Light.Easy.Scim.Web;
using Light.Easy.Domain.Web;
using Light.Easy.Domain.Web.Extensions;
using Light.Easy.Scim.BusinessLogic;
using Light.Easy.Scim.BusinessLogic.Abstractions;
using Light.Easy.Scim.Web.ExceptionHandlers;
using Light.Easy.Web.Scim.DataAccess;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public class Startup : EasyStartupBase
{
    public Startup(IConfiguration configuration, IWebHostEnvironment env)
        : base(configuration, env)
    {
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        ConfigureBase(app, env);
    }

    public void ConfigureServices(IServiceCollection services)
    {
        this.ConfigureServicesBase(services);

        services.AddApiVersioning(options =>
        {
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.ReportApiVersions = true;
            options.ApiVersionReader = new UrlSegmentApiVersionReader();
        });

        services.AddScoped<IScimService, ScimService>();

        services.AddScoped<IAccountService, AccountService>()
            .AddSqlServerDb<ScimDbContext, ScimDbContext>();

        services.AddAuthentication(x =>
        {
            x.AddScheme<BasicAuthenticationHandler>("Basic", null);
            x.DefaultAuthenticateScheme = "Basic";
            x.DefaultChallengeScheme = "Basic";
        });

        services.AddExceptionHandler<NotFoundHandler>();
        services.AddExceptionHandler<DuplicateHandler>();
        services.AddExceptionHandler<GenericHandler>();
    }
}
