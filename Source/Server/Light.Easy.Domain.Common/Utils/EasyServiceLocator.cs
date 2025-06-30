namespace Light.Easy.Domain.Web.Utils
{
    using Microsoft.Extensions.DependencyInjection;
    using System;

    public static class EasyServiceLocator
    {
        private static IServiceProvider serviceProvider;

        public static IServiceProvider ServiceProvider
        {
            get
            {
                if (serviceProvider == null)
                {
                    throw new InvalidOperationException("Service provider is not set.");
                }

                return serviceProvider;
            }

            set
            {
                if (serviceProvider != null)
                {
                    throw new InvalidOperationException("Service provider is already set.");
                }

                serviceProvider = value;
            }
        }

        public static T GetService<T>() => ServiceProvider.GetService<T>();

        public static T GetRequiredService<T>() => ServiceProvider.GetRequiredService<T>();
    }
}
