using Light.Easy.Osf.BusinessLogic;
using Light.Easy.Osf.BusinessLogic.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Light.Easy.Osf.ServiceLocator
{
    public static class ServiceLocator
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            return services
                .AddScoped<ILigService, LigService>();
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            return services;
        }
    }
}
