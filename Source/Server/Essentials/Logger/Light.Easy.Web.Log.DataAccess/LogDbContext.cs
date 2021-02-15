namespace Light.Easy.Web.Log.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class LogDbContext : SqlServerDbContext
    {
        private readonly string connectionString;

        public LogDbContext(IConfiguration configuration) : base()
        {

            this.connectionString = configuration.GetConnectionString("log");
        }

        public override string ConnectionString
        {
            get
            {
                return this.connectionString;
            }
        }
    }
}
