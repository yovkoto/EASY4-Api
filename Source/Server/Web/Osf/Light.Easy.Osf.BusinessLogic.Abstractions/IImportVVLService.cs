namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.VVL;
    using OfficeOpenXml;

    public interface IImportVVLService
    {
        Task ImportVVL(List<ExcelRangeBase> records);
    }
}
