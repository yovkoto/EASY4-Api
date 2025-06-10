namespace Light.Easy.Scim.BusinessLogic.ExcelProcessing.Common
{
    using Light.Easy.Scim.Domain.Classes.Processing;

    public interface IExcelCellProcessor
    {
        void Process(PreProcessedExcelCell cell);
    }
}
