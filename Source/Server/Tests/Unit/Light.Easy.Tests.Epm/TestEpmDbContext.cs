namespace Light.Easy.Tests.Epm
{
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class TestEpmDbContext : EpmDbContext
    {
        public TestEpmDbContext(IConfiguration configuration) : base(configuration)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase(databaseName: "TestEpmDbContext");
        }
    }
}
