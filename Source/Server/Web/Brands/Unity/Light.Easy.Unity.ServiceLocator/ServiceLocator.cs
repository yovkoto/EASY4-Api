namespace Light.Easy.Unity.ServiceLocator
{
    using Light.Easy.Unity.BusinessLogic;
    using Light.Easy.Unity.BusinessLogic.Abstractions;
    using Microsoft.Extensions.DependencyInjection;

    public static class ServiceLocator
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IUnityService, UnityService>();

            return services;
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            return services;
        }
    }
}
