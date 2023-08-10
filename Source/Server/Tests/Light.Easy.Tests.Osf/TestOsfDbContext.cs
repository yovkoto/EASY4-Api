namespace Light.Easy.Tests.Osf
{
    using Light.Easy.Osf.DataAccess;
    using Microsoft.EntityFrameworkCore;

    public class TestOsfDbContext : OsfDbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase(databaseName: "TestOsfDatabase");
        }
    }
}
