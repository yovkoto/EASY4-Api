namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.DataAccess;
    using Light.Easy.Osf.Domain.VVL;
    using Microsoft.EntityFrameworkCore;
    using OfficeOpenXml;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class VVLService : IVVLService
    {
        private readonly OsfDbContext dbContext;

        public VVLService(OsfDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<ImportVVL>> GetVVLData() => await this.dbContext.ImportVVLs.Where(x => x.IsActive == true).ToListAsync();

        public async Task<ImportVVL> GetVVLData(string cellCode)
            => await this.dbContext.ImportVVLs.FirstOrDefaultAsync(x => x.IsActive == true && x.Cellcode == cellCode);

        public async Task ImportVVL(List<ExcelRangeBase> records)
        {
            List<string?> values = new List<string?>();

            var existingRecords = this.dbContext.ImportVVLs.Where(x => x.IsActive == true);
            foreach (var existingRecord in existingRecords)
            {
                existingRecord.IsActive = false;
            }

            if (existingRecords.Any())
            {
                this.dbContext.SaveChanges();
            }

            foreach (var record in records)
            {
                values.Add(record.Value?.ToString());
                if (values.Count <= 5) continue;

                var importVVL = new ImportVVL
                {
                    Cellcode = values[0],
                    TariffOption = values[1],
                    RabattSOC = values[2],
                    SOCTwo = values[3],
                    TippText = values[4],
                    MtId = int.Parse(values[5]),
                    IsActive = true,
                };

                await this.dbContext.ImportVVLs.AddAsync(importVVL);
                this.dbContext.SaveChanges();

                values.Clear();
            }
        }
    }
}
