namespace Light.Easy.Web.Scim.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Scim.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class ScimDbContext : SqlServerDbContext
    {
        private readonly string connectionString;

        public static string DefaultSchema = "scim"; // Optional, if you're using a separate schema

        public ScimDbContext()
        {
        }

        public ScimDbContext(IConfiguration configuration)
            : base(configuration)
        {
            this.connectionString = configuration.GetConnectionString(typeof(ScimDbContext).Name);
        }

        public override string MigrationsAssembly => "Light.Easy.Migrations.Scim";
        public override string ConnectionString => this.connectionString;
        public DbSet<AccessRight> AccessRights { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ScimDbContext).Assembly);

            // Optional: Define schema
            modelBuilder.HasDefaultSchema(DefaultSchema);

            // Add any custom model configs here if needed
        }
    }
}
