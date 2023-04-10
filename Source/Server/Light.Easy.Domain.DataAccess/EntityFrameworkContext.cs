namespace Light.Easy.Domain.DataAccess
{
    using Microsoft.EntityFrameworkCore;

    public abstract class EntityFrameworkContext : DbContext
    {
        /// <summary>
        /// Gets the connection string from the data base.
        /// </summary>
        public abstract string ConnectionString { get; }

        public abstract string ConnectionStringMongoDb { get; }

        public abstract string MigrationsAssembly { get; }
    }
}
