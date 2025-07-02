namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.VVL;
    using OfficeOpenXml;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IVVLService
    {
        Task ImportVVL(List<ExcelRangeBase> records);

        Task<List<ImportVVL>> GetVVLData();

        Task<ImportVVL> GetVVLData(string cellCode);
    }
}
