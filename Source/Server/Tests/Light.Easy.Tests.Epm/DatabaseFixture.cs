namespace Light.Easy.Tests.Epm
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class DatabaseFixture : IDisposable
    {
        public TestEpmDbContext DbContext { get; private set; }

        public DatabaseFixture()
        {
            this.DbContext = new TestEpmDbContext();
            this.DbContext.SaveChanges();
        }

        public void Dispose()
        {
            this.DbContext.Dispose();
        }
    }
}
