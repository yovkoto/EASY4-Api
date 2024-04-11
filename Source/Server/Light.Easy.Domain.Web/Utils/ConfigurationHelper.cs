namespace Light.Easy.Domain.Web.Utils
{
    using System;
    using Microsoft.Extensions.Configuration;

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
