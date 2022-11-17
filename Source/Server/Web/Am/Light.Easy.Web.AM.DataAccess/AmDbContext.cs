namespace Light.Easy.Web.Am.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class AmDbContext : SqlServerDbContext
    {
        public static string DefaultSchema = "am";
        private readonly string connectionString;

        public AmDbContext(IConfiguration configuration)
        {
            this.connectionString = configuration.GetConnectionString(typeof(AmDbContext).Name);
        }

        public override string MigrationsAssembly => "Light.Easy.Migrations.Am";

        public override string ConnectionString
        {
            get
            {
                return this.connectionString;
            }
        }

        public DbSet<Account> Account { get; set; }

        public DbSet<AccountBookingPackage> AccountBookingPackage { get; set; }

        public DbSet<AccountBookingPackageType> AccountBookingPackageType { get; set; }

        public DbSet<VAccountBooking> VAccountBooking { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AmDbContext).Assembly);
        }
    }
}
