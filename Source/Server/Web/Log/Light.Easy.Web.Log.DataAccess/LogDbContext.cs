namespace Light.Easy.Web.Log.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class LogDbContext : SqlServerDbContext
    {
        private readonly string connectionString;
        private readonly string connectionStringMongoDb;

        public static readonly string ContextKey = "log";

        public LogDbContext(IConfiguration configuration)
        {
            this.connectionString = configuration.GetConnectionString(typeof(LogDbContext).Name);
            this.connectionStringMongoDb = configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");
        }

        public override string MigrationsAssembly => "Light.Easy.Migrations.Log";

        public override string ConnectionString => this.connectionString;

        public override string ConnectionStringMongoDb => this.connectionStringMongoDb;

        public DbSet<LogWebRequest> WebRequests { get; set; }

        public DbSet<LogJournal> LogJournals { get; set; }

        public DbSet<BusMessageEntity> BusMessages { get; set; }

        public DbSet<SendMessageLogEntity> SendMessages { get; set; }

        public DbSet<MonitoringEntity> Monitoring { get; set; }

        public DbSet<MonitoringStatusType> MonitoringStatuses { get; set; }

        public DbSet<MonitoringType> MonitoringTypes { get; set; }

        public DbSet<JournalType> JournalTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LogDbContext).Assembly);
        }
    }
}
