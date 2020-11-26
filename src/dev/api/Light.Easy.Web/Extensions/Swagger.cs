using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Builder;

namespace Light.Easy.Web.Extensions
{
    public static class SwaggerExtensions
    {
        public static void SwaggerSetup(this IServiceCollection services, IConfiguration config)
        {
            var settings = GetSwaggerSettings(config);
            if (settings.Version != null)
            {
                services.AddSwaggerGen(c =>
                {
                    c.SwaggerDoc(settings.Version, settings);
                    //c.OperationFilter<AddAuthHeaderOperationFilter>();
                    //c.AddSecurityDefinition(config["AzureAD:DefaultScope"], new OpenApiSecurityScheme
                    //{
                    //    Description = "`Token only!!!` - without `Bearer_` prefix",
                    //    Type = SecuritySchemeType.Http,
                    //    BearerFormat = "JWT",
                    //    In = ParameterLocation.Header,
                    //    Scheme = "bearer"
                    //});
                });
            }
        }

        internal static void SetupSwaggerUi(this IApplicationBuilder app, IConfiguration config)
        {
            var settings = GetSwaggerSettings(config);
            if (settings.Version != null)
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint($"/swagger/{settings.Version}/swagger.json", $"{settings.Title} - {settings.Version}");
                    c.DefaultModelsExpandDepth(-1);
                });
            }
        }

        private static OpenApiInfo GetSwaggerSettings(IConfiguration config)
        {
            OpenApiInfo settings = null;
            config.GetSection("Swagger").Bind(settings ??= new OpenApiInfo());
            return settings;
        }
    }
}
