namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.VVL;
    using OfficeOpenXml;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface ITippService
    {
        Task<List<ImportTipp>> GetTippData();

        Task<ImportTipp> GetTippCellcode(string cellCode);

        Task ImportTipp(List<ExcelRangeBase> records);
    }
}
