namespace Light.Easy.Migrations.Executor
{
    using Light.Easy.Web.EPM.DataAccess;
    using Light.Easy.Web.IO.DataAccess;
    using Microsoft.EntityFrameworkCore.Design;
    using Microsoft.Extensions.Configuration;
    using System.IO;

    class IoContextFactory : IDesignTimeDbContextFactory<IoDbContext>
    {
        public IoDbContext CreateDbContext(string[] args)
        {
            // Build config
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.Migrations.json", optional: false, reloadOnChange: true)
                .Build();

            var db = new IoDbContext(config);

            return db;
        }
    }
}
