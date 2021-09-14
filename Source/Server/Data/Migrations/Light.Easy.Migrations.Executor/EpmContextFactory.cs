namespace Light.Easy.Migrations.Executor
{
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore.Design;
    using Microsoft.Extensions.Configuration;
    using System.IO;

    class EpmContextFactory : IDesignTimeDbContextFactory<EpmDbContext>
    {
        public EpmDbContext CreateDbContext(string[] args)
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
            //var optionsBuilder = new DbContextOptionsBuilder<BookingDbContext>();
            //var connectionString = config.GetConnectionString(nameof(LoopDb));



            // optionsBuilder.UseSqlServer(connectionString, b => b.MigrationsAssembly("Bgf.Data.Migrations"));
            var db = new EpmDbContext(config);
            // db.SeedAdditonalDdlObjects();
            return db;
        }
    }
}
