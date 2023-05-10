namespace Light.Easy.Web.IO.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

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

        public override string MigrationsAssembly => "Light.Easy.Migrations.Io";

        public override string ConnectionString => this.connectionString;

        public override string ConnectionStringMongoDb => this.connectionStringMongoDb;
    }
}
