namespace Light.Easy.Migrations.Executor
{
    using Light.Easy.Booking.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    class BookingContextFactory : IDesignTimeDbContextFactory<BookingDbContext>
    {
        public BookingDbContext CreateDbContext(string[] args)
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
            var db = new BookingDbContext(config);
            // db.SeedAdditonalDdlObjects();
            return db;
        }
    }
}
