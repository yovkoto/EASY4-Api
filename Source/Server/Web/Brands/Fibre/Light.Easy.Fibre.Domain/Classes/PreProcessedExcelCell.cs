namespace Light.Easy.Fibre.Domain.Classes
{
    using NPOI.SS.UserModel;

    public class PreProcessedExcelCell
    {
        public ICell RawCell { get; set; }
        public string TextValue { get; set; }
    }
}
