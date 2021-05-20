namespace Light.Easy.Domain.Web.Extensions
{
    using Microsoft.AspNetCore.Builder;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.OpenApi.Models;

    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerSetup(this IServiceCollection services, IConfiguration config)
        {
            var settings = GetSwaggerSettings(config);
            if (settings.Version != null)
            {
                services.AddSwaggerGen(c =>
                {
                    c.CustomSchemaIds(type => type.ToString());

                    c.SwaggerDoc(settings.Version, settings);

                    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        In = ParameterLocation.Header,
                        Description = "Please insert JWT with Bearer into field",
                        Name = "Authorization",
                        Type = SecuritySchemeType.ApiKey
                    });

                    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
                    {
                     new OpenApiSecurityScheme
                        {
                         Reference = new OpenApiReference
                         {
                           Type = ReferenceType.SecurityScheme,
                           Id = "Bearer"
                         }
                        },
                      new string[] { }
                    }
                  });
                });
            }
            return services;
        }

        public static void SetupSwaggerUi(this IApplicationBuilder app, IConfiguration config)
        {
            var settings = GetSwaggerSettings(config);
            if (settings.Version != null)
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint($"/swagger/{settings.Version}/swagger.json", $"{settings.Title} ({System.Environment.MachineName}) - {settings.Version}");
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
