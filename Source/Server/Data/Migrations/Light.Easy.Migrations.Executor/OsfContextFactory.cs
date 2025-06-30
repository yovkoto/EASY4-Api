namespace Light.Easy.Migrations.Executor
{
    using Light.Easy.Osf.DataAccess;
    using Microsoft.EntityFrameworkCore.Design;
    using Microsoft.Extensions.Configuration;
    using System.IO;

    internal class OsfContextFactory : IDesignTimeDbContextFactory<OsfDbContext>
    {
        public OsfDbContext CreateDbContext(string[] args)
        {
            // if (!System.Diagnostics.Debugger.IsAttached)
            // {
            //     System.Diagnostics.Debugger.Launch();
            // }

            // Build config
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.Migrations.json", optional: false, reloadOnChange: true)
                .Build();

            //// Get connection string
            // var optionsBuilder = new DbContextOptionsBuilder<BookingDbContext>();
            // var connectionString = config.GetConnectionString(nameof(LoopDb));

            // optionsBuilder.UseSqlServer(connectionString, b => b.MigrationsAssembly("Bgf.Data.Migrations"));
            var db = new OsfDbContext(config);

            // db.SeedAdditonalDdlObjects();
            return db;
        }
    }
}
