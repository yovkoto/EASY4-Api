namespace Light.Easy.Fibre.Domain.Classes.Processing
{
    using NPOI.SS.UserModel;

    public class PreProcessedExcelCell
    {
        public PreProcessedExcelRow Row { get; set; }
        public ICell SourceCell { get; set; }
        public string TextValue { get; set; }
    }
}
