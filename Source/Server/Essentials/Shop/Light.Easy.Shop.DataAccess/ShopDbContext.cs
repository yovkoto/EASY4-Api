namespace Light.Easy.Shop.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Shop.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class ShopDbContext : SqlServerDbContext
    {
        private readonly string connectionString;
        private readonly string connectionStringMongoDb;

        public static string DefaultSchema { get; set; } = "shop";

        public ShopDbContext(IConfiguration configuration)
            : base()
        {
            this.connectionString = configuration.GetConnectionString(typeof(ShopDbContext).Name);
            this.connectionStringMongoDb = configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");
#if DEBUG
            if (this.connectionString == null)
            {
                this.connectionString = "Server=tcp:easy4-srv.database.windows.net,1433;Initial Catalog=easy4_test;Persist Security Info=False;User ID=easy4_admin;Password=41d0bf74f49a026961367e4e5b9efaa45648e5407e9504c12a75c4d755c8edc!b;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
            }
#endif
        }

        public override string MigrationsAssembly => "Light.Easy.Migrations.Shop";

        public override string ConnectionString => this.connectionString;

        public override string ConnectionStringMongoDb => this.connectionStringMongoDb;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        public DbSet<Product> Product { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShopDbContext).Assembly);
        }
    }
}
