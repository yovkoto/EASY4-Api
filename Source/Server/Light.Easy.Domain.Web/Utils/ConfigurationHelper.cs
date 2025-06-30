namespace Light.Easy.Domain.Web.Utils
{
    using Microsoft.Extensions.Configuration;
    using System;

    public class ConfigurationHelper
    {
        public static IConfiguration FromJson(string path = null)
        {
            path ??= System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "appsettings.Shared.json");

            return new ConfigurationBuilder()
                .AddJsonFile(path, optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();
        }
    }
}
