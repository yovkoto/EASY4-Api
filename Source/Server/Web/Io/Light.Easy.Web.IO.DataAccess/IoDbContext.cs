namespace Light.Easy.Web.IO.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.IO.Domain.Models;
    using Light.Easy.Web.IO.Domain.Temo;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class IoDbContext : SqlServerDbContext
    {
        public static string DefaultSchema = "io";
        private readonly string connectionString;
        private readonly string connectionStringMongoDb;

        public IoDbContext(IConfiguration configuration)
        {
            this.connectionString = configuration.GetConnectionString(typeof(IoDbContext).Name);
            this.connectionStringMongoDb = configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(IoDbContext).Assembly);

            modelBuilder.HasDefaultSchema(IoDbContext.DefaultSchema);
        }

        public override string MigrationsAssembly => "Light.Easy.Migrations.Io";

        public override string ConnectionString => this.connectionString;

        public override string ConnectionStringMongoDb => this.connectionStringMongoDb;

        public DbSet<UctDialer> UctDialer { get; set; }

        public DbSet<EmailBlackList> EmailBlackList { get; set; }
    }
}
