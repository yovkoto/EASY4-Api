namespace Light.Easy.Migrations.Executor
{
    using Light.Easy.Web.Log.DataAccess;
    using Microsoft.EntityFrameworkCore.Design;
    using Microsoft.Extensions.Configuration;
    using System.IO;

    internal class LogContextFactory : IDesignTimeDbContextFactory<LogDbContext>
    {
        public LogDbContext CreateDbContext(string[] args)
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
            var db = new LogDbContext(config);

            // db.SeedAdditonalDdlObjects();
            return db;
        }
    }
}
