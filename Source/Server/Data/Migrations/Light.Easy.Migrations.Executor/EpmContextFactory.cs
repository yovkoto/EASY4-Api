namespace Light.Easy.Migrations.Executor
{
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore.Design;
    using Microsoft.Extensions.Configuration;
    using System.IO;

    internal class EpmContextFactory : IDesignTimeDbContextFactory<EpmDbContext>
    {
        public EpmDbContext CreateDbContext(string[] args)
        {
            // Build config
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.Migrations.json", optional: false, reloadOnChange: true)
                .Build();

            var db = new EpmDbContext(config);

            return db;
        }
    }
}
