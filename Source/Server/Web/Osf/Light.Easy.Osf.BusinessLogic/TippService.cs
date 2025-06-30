namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.DataAccess;
    using Light.Easy.Osf.Domain.VVL;
    using Microsoft.EntityFrameworkCore;
    using OfficeOpenXml;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class TippService : ITippService
    {
        private readonly OsfDbContext dbContext;

        public TippService(OsfDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<ImportTipp>> GetTippData() => await this.dbContext.ImportTipps.ToListAsync();

        public async Task<ImportTipp> GetTippCellcode(string cellCode)
            => await this.dbContext.ImportTipps.FirstOrDefaultAsync(x => x.CellCode == cellCode);

        public async Task ImportTipp(List<ExcelRangeBase> records)
        {
            List<string?> values = new List<string?>();

            foreach (var record in records)
            {
                values.Add(record.Value?.ToString());
                if (values.Count <= 12) continue;

                var importTipp = new ImportTipp
                {
                    CampCode = values[0],
                    CellCode = values[1],
                    ProductFamilyIds = values[2],
                    ProductFamilyName = values[3],
                    CatKey = values[4],
                    BrandKey = values[5],
                    TippType = values[6],
                    TransActionType = values[7],
                    Beschreibung = values[8],
                    TariffOption = values[9],
                    SOC = values[10],
                    Ebene = values[11],
                    Hinweis = values[12],
                };

                await this.dbContext.ImportTipps.AddAsync(importTipp);
                this.dbContext.SaveChanges();

                values.Clear();
            }
        }
    }
}
