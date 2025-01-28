namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common
{
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public interface IExcelCellProcessor
    {
        void Process(PreProcessedExcelCell cell);
    }
}
