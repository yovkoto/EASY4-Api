namespace Light.Easy.Tests.Epm
{
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;

    public class TestEpmDbContext : EpmDbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseInMemoryDatabase(databaseName: "TestEpmDatabase1");
        }
    }
}
