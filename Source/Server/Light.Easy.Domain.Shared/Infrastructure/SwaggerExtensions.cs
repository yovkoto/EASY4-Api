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
            return services;
        }

        public static void SetupSwaggerUi(this IApplicationBuilder app, IConfiguration config)
        {
            var settings = GetSwaggerSettings(config);
            if (settings.Version != null)
            {
                settings.Description += $" ({System.Environment.MachineName})";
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
