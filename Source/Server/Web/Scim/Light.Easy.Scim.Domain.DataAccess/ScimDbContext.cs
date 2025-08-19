namespace Light.Easy.Web.Scim.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Scim.Domain.DataAccess.Entities;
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
        public DbSet<AccessRight> AccessRight { get; set; }
        public DbSet<ScimAccount> Account { get; set; }
        public DbSet<Membership> Membership { get; set; }
        public DbSet<ScimDefinitionVersion> Version { get; set; }
        public DbSet<Property> Property { get; set; }
        public DbSet<AccountProperty> AccountProperty { get; set; }
        public DbSet<ViewSPROCTest> TEST { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ScimDbContext).Assembly);

            // Optional: Define schema
            modelBuilder.HasDefaultSchema(DefaultSchema);

            // Add any custom model configs here if needed
        }
    }
}