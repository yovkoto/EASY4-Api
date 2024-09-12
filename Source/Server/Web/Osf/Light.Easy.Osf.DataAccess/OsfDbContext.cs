namespace Light.Easy.Osf.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Osf.Domain.Entities;
    using Light.Easy.Osf.Domain.VVL;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class OsfDbContext : SqlServerDbContext
    {
        public static string DefaultSchema = "osf";

        private readonly string connectionString;

        public OsfDbContext()
        {
        }

        public OsfDbContext(IConfiguration configuration)
            : base(configuration)
        {
            this.connectionString = configuration.GetConnectionString(typeof(OsfDbContext).Name);
        }

        public override string MigrationsAssembly => "Light.Easy.Migrations.Osf";

        public override string ConnectionString => this.connectionString;

        public DbSet<ContractSummary> ContractSummaries { get; set; }

        public DbSet<ImportVVL> ImportVVLs { get; set; }

        public DbSet<ImportTipp> ImportTipps { get; set; }

        public DbSet<Lead> Leads { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OsfDbContext).Assembly);
        }
    }
}
