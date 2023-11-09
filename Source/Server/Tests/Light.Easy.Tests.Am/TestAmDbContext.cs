namespace Light.Easy.Tests.Am
{
    using Light.Easy.Web.Am.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class TestAmDbContext : AmDbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase(databaseName: "TestAmDatabase1");
        }
    }
}
