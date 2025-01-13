namespace Light.Easy.Fibre.Domain.Classes.Processing
{
    using NPOI.SS.UserModel;

    public class PreProcessedExcelCell
    {
        public ICell RawCell { get; set; }
        public string TextValue { get; set; }
    }
}
