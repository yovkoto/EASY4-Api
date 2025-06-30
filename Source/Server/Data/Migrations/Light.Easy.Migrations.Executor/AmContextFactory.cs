namespace Light.Easy.Migrations.Executor
{
    using Light.Easy.Web.Am.DataAccess;
    using Microsoft.EntityFrameworkCore.Design;
    using Microsoft.Extensions.Configuration;
    using System.IO;

    internal class AmContextFactory : IDesignTimeDbContextFactory<AmDbContext>
    {
        public AmDbContext CreateDbContext(string[] args)
        {
            // Build config
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.Migrations.json", optional: false, reloadOnChange: true)
                .Build();

            var db = new AmDbContext(config);

            return db;
        }
    }
}
