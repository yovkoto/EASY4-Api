namespace Light.Easy.Domain.DataAccess
{
    using Microsoft.EntityFrameworkCore;
    using System;

    public abstract class SqlServerDbContext : EntityFrameworkContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // optionsBuilder.LogTo(Console.WriteLine);
            optionsBuilder.UseSqlServer(this.ConnectionString, sqlOptions => sqlOptions
                           .EnableRetryOnFailure(
                               maxRetryCount: 10,
                               maxRetryDelay: TimeSpan.FromSeconds(30),
                               errorNumbersToAdd: null).MigrationsAssembly(this.MigrationsAssembly));
        }
    }
}
