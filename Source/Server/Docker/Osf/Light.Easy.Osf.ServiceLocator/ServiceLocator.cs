namespace Light.Easy.Osf.ServiceLocator
{
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.Extensions.DependencyInjection;

    public static class ServiceLocator
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            return services
                .AddScoped<ILigService, LigService>()
                .AddScoped<ISessionService, SessionService>()
                .AddScoped<ILigCallbackService, LigCallbackService>();
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            return services;
        }
    }
}
