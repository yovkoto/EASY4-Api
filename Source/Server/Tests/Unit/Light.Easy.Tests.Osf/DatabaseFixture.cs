namespace Light.Easy.Tests.Osf
{
    using System;
    using System.Collections.Generic;

    public class DatabaseFixture : IDisposable
    {
        public DatabaseFixture()
        {
            this.DbContext = new TestOsfDbContext();
            string csId = "968ade44-0180-4ad5-bc1a-c4bc8a07828e";
            // ... initialize data in the test database ...
            var contractSummaries = new List<Easy.Osf.Domain.Entities.ContractSummary>
                {
                    new Easy.Osf.Domain.Entities.ContractSummary { ContractSummaryId = csId, FileName = "John Doee.txt" },
                    new Easy.Osf.Domain.Entities.ContractSummary
                    {
                        ContractSummaryId = Guid.NewGuid().ToString(),
                    }
                };

            this.DbContext.ContractSummaries.AddRange(contractSummaries);
            this.DbContext.SaveChanges();
        }

        public void Dispose()
        {
            // ... clean up test data from the database ...
            this.DbContext.Dispose();
        }

        public TestOsfDbContext DbContext { get; private set; }
    }
}
