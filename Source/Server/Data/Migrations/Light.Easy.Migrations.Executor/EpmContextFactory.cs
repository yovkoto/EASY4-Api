namespace Light.Easy.Migrations.Executor
{
    using System.IO;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore.Design;
    using Microsoft.Extensions.Configuration;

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
