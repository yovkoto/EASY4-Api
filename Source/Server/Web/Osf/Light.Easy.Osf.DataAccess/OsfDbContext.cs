namespace Light.Easy.Osf.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class OsfDbContext : SqlServerDbContext
    {
        public static string DefaultSchema = "osf";
        private readonly string connectionString;

        public OsfDbContext(IConfiguration configuration)
        {
            this.connectionString = configuration.GetConnectionString(typeof(OsfDbContext).Name);
        }

        public override string MigrationsAssembly => "Light.Easy.Migrations.Osf";

        public override string ConnectionString
        {
            get
            {
                return this.connectionString;
            }
        }

        public DbSet<Osf.Domain.Entities.ContractSummary> ContractSummaries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OsfDbContext).Assembly);
        }
    }
}
