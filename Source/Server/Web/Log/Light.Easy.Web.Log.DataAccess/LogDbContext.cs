namespace Light.Easy.Web.Log.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class LogDbContext : SqlServerDbContext
    {
        public const string ContextKey = "Log";

        private readonly string connectionString;

        public LogDbContext(IConfiguration configuration)
        {
            this.connectionString = configuration.GetConnectionString(LogDbContext.ContextKey);
        }

        public override string ConnectionString
        {
            get
            {
                return this.connectionString;
            }
        }

        public DbSet<LogWebRequest> WebRequests { get; set; }

        public DbSet<LogJournal> LogJournals { get; set; }
    }
}
