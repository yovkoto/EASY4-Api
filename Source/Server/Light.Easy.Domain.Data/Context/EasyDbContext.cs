namespace Light.Easy.Domain.Data.Context
{
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class EasyDbContext : SqlServerDbContext
    {
        protected readonly string connectionString;

        public EasyDbContext(IConfiguration configuration, 
            string defaultConnection) : base()
        {
            this.connectionString = configuration.GetConnectionString(defaultConnection);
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
