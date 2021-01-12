namespace Light.Easy.Core.DataAccess
{
    using Microsoft.EntityFrameworkCore;

    public abstract class SqlServerDbContext : EntityFrameworkContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(this.ConnectionString);
        }
    }
}
