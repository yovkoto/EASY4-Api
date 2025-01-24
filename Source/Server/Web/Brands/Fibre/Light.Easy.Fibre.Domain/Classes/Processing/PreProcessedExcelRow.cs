namespace Light.Easy.Fibre.Domain.Classes.Processing
{
    using NPOI.SS.UserModel;

    public class PreProcessedExcelRow
    {
        public IRow SourceRow { get; set; }
        public PreProcessedExcelSheet WorkSheet { get; set; }
        public int RowNumber { get; set; }
        public List<PreProcessedExcelCell> Cells { get; set; }
        public PreProcessedExcelCell TitleCell => Cells.First();
        public int LastCellIndex => Cells.Count - 1;
    }
}
