namespace Light.Easy.Tests.Epm
{
    using Microsoft.Extensions.Configuration;
    using Microsoft.IdentityModel.Protocols;
    using System;
    using System.IO;

    public class DatabaseFixture : IDisposable
    {
        public TestEpmDbContext DbContext { get; private set; }
        public IConfiguration Configuration { get; private set; }

        public DatabaseFixture()
        {
            string currentDirectory = Directory.GetCurrentDirectory();

            // Navigate up three directories
            for (int i = 0; i < 5; i++)
            {
                currentDirectory = Directory.GetParent(currentDirectory)?.FullName;
                if (currentDirectory == null)
                    return;
            }

            string targetDirectory = Path.Combine(currentDirectory, "Web", "Epm", "Light.Easy.Web.EPM.Api");

            // Build the configuration
            IConfigurationBuilder configBuilder = new ConfigurationBuilder()
                .SetBasePath(targetDirectory) 
                .AddJsonFile("appsettings.json");

            Configuration = configBuilder.Build();

            // Pass the initialized Configuration to TestEpmDbContext
            this.DbContext = new TestEpmDbContext(Configuration);
        }

        public void Dispose() => this.DbContext.Dispose();
    }
}
