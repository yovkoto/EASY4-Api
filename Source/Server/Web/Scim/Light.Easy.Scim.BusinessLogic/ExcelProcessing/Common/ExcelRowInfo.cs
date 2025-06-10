namespace Light.Easy.Scim.BusinessLogic.ExcelProcessing.Common
{
    using Light.Easy.Scim.Domain.Classes.Processing;

    public class ExcelRowInfo
    {
        public PreProcessedExcelRow Row { get; set; }
        public int Index { get; set; }
        public string Title { get; set; }
    }
}
