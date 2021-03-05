namespace Light.Easy.Osf.ServiceLocator
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.Extensions.DependencyInjection;

    public static class ServiceLocator
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<ILigService, LigService>()
                    .AddScoped<ISessionService, SessionService>()
                    .AddScoped<ILigCallbackService, LigCallbackService>()
                    .AddScoped<ICustomerSearchService, CustomerSearchService>()
                    .AddScoped<IInstalledBaseService, InstalledBaseService>()
                    .AddScoped<IJsonDataService, JsonDataService>()
                    .AddSingleton<IHttpHelperService, HttpHelperService>()
                    .AddSingleton<ICache, Cache.Redis.Cache>();

            return services;
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            return services;
        }
    }
}
