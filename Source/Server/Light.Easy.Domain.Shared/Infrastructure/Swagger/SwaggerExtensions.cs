namespace Light.Easy.Domain.Shared.Infrastructure.Swagger
{
    using System;
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.OpenApi.Any;
    using Microsoft.OpenApi.Interfaces;
    using Microsoft.OpenApi.Models;

    public static class SwaggerExtensions
    {
        private static ApiVersionigInfo GetApiVersioning(IConfiguration config, out bool hasApiVersioning)
        {
            hasApiVersioning = false;
            ApiVersionigInfo result = null;

            var versioningSection = config.GetSection("Swagger:ApiVersioning");

            if (versioningSection != null)
            {
                result = versioningSection.Get<ApiVersionigInfo>();

                hasApiVersioning = result != null && result.Versions != null;
            }

            return result;
        }

        public static IServiceCollection AddSwaggerSetup(this IServiceCollection services, IConfiguration config)
        {
            var settings = GetSwaggerSettings(config);

            string disco = config.GetValue<string>("Easy:Auth:OpenIdConnect:DiscoveryDocument");

            if (settings.Version != null)
            {
                services.AddSwaggerGen(c =>
                {
                    c.CustomSchemaIds(type => type.ToString());

                    var versioningInfo = GetApiVersioning(config, out var hasApiVersioning);

                    if (hasApiVersioning)
                    {
                        foreach (var currentVersion in versioningInfo.Versions)
                        {
                            c.SwaggerDoc(currentVersion.Name, new OpenApiInfo
                            {
                                Title = settings.Title,
                                Version = currentVersion.Name,
                                Description = settings.Description
                            });
                        }
                    }
                    else
                    {
                        c.SwaggerDoc(settings.Version, settings);
                    }

                    var oidcScheme = new OpenApiSecurityScheme()
                    {
                        In = ParameterLocation.Header,
                        Description = "Please insert JWT with Bearer into field",
                        Name = "Authorization",
                        Type = SecuritySchemeType.OpenIdConnect,
                        OpenIdConnectUrl = new Uri($"{disco}/.well-known/openid-configuration"), // https://accounts.google.com/.well-known/openid-configuration
                        Extensions = new Dictionary<string, IOpenApiExtension>
                        {
                        { "x-tokenName", new OpenApiString("id_token") }
                        }
                    };
                    c.AddSecurityDefinition("Oidc", oidcScheme);
                    c.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Oidc"
                                }
                            },
                            new string[] { }
                        }
                    });

                    var schemeOauth = new OpenApiSecurityScheme()
                    {
                        In = ParameterLocation.Header,
                        Description = "Please insert JWT with Bearer into field",
                        Name = "Authorization",
                        Type = SecuritySchemeType.OAuth2,
                        Flows = new OpenApiOAuthFlows()
                        {
                            ClientCredentials = new OpenApiOAuthFlow()
                            {
                                AuthorizationUrl = new Uri($"{disco}/simplesaml/module.php/oidc/authorize.php"),
                                TokenUrl = new Uri($"{disco}/simplesaml/module.php/oidc/token.php"),
                                RefreshUrl = new Uri($"{disco}/simplesaml/module.php/oidc/token.php"),
                                Scopes = new Dictionary<string, string>
                                {
                                { "vodafone", "Vodafone" }
                                },
                            },
                            Password = new OpenApiOAuthFlow()
                            {
                                AuthorizationUrl = new Uri($"{disco}/simplesaml/module.php/oidc/authorize.php"),
                                TokenUrl = new Uri($"{disco}/simplesaml/module.php/oidc/token.php"),
                                RefreshUrl = new Uri($"{disco}/simplesaml/module.php/oidc/token.php"),
                                Scopes = new Dictionary<string, string>
                                {
                                { "openid", "Oidc standard" },
                                { "vodafone", "Vodafone" }
                                },
                            }
                        }
                    };
                    c.AddSecurityDefinition("OAuth2", schemeOauth);
                    c.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                Type = ReferenceType.SecurityScheme,
                                Id = "OAuth2"
                                }
                            },
                            new string[] { }
                        }
                    });
                    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        In = ParameterLocation.Header,
                        Description = "Please insert JWT with Bearer into field",
                        Name = "Authorization",
                        Type = SecuritySchemeType.ApiKey
                    });
                    c.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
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

                    c.EnableAnnotations();
                });
                services.AddSwaggerGenNewtonsoftSupport();
            }

            return services;
        }

        public static void SetupSwaggerUi(this IApplicationBuilder app, IConfiguration config, IHostEnvironment hostingEnvironment)
        {
            var settings = GetSwaggerSettings(config);
            if (settings.Version != null)
            {
                string basePath = config.GetValue<string>("Swagger:BasePath") ?? string.Empty;
                if (!basePath.StartsWith('/'))
                {
                    basePath = '/' + basePath;
                }

                app.UseSwagger(options =>
                {
                    options.PreSerializeFilters.Add((swagger, httpReq) =>
                    {
                        var scheme = httpReq.Host.Host.StartsWith("localhost", StringComparison.OrdinalIgnoreCase) ? "http" : "https";
                        swagger.Servers = new List<OpenApiServer>() { new OpenApiServer() { Url = $"{scheme}://{httpReq.Host}{basePath}" } };
                    });
                });

                app.UseSwaggerUI(c =>
                {
                    var versioningInfo = GetApiVersioning(config, out var hasApiVersioning);

                    var endpointName = $"{settings.Title} ({Environment.MachineName}) - {settings.Version}";

                    if (hasApiVersioning)
                    {
                        foreach (var apiVersionInfo in versioningInfo.Versions)
                        {
                            // Apparently, the base path doesn't get applied & needs to be set.
                            var apiPath = string.IsNullOrWhiteSpace(basePath) || basePath == "/"
                                            ? apiVersionInfo.Path
                                            : $"{basePath}/{apiVersionInfo.Path}";

                            c.SwaggerEndpoint(apiPath, endpointName);
                        }
                    }
                    else
                    {
                        c.SwaggerEndpoint($"{settings.Version}/swagger.json", endpointName);
                    }

                    c.DefaultModelsExpandDepth(-1);

                    if (hostingEnvironment.IsDevelopment())
                    {
                        c.OAuthClientId(config.GetValue<string>("Easy:Auth:OpenIdConnect:ClientId"));
                        c.OAuthClientSecret(config.GetValue<string>("Easy:Auth:OpenIdConnect:ClientSecret"));
                    }

                    c.OAuthScopeSeparator(" ");
                    c.OAuthUsePkce();
                    c.OAuth2RedirectUrl(config.GetValue<string>("Easy:Auth:OpenIdConnect:RedirectUrl"));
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
