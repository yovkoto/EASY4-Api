namespace Light.Easy.Migrations.Executor
{
    using Light.Easy.Web.Scim.DataAccess;
    using Microsoft.EntityFrameworkCore.Design;
    using Microsoft.Extensions.Configuration;
    using System.IO;

    internal class ScimContextFactory : IDesignTimeDbContextFactory<ScimDbContext>
    {
        public ScimDbContext CreateDbContext(string[] args)
        {
            // Build config
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.Migrations.json", optional: false, reloadOnChange: true)
                .Build();

            var db = new ScimDbContext(config);

            return db;
        }
    }
}
