namespace Light.Easy.Fibre.Domain.Classes.Processing
{
    public class PreProcessedExcelRow
    {
        public List<PreProcessedExcelCell> Cells { get; set; }

        public int RowNumber { get; set; }
        public int LastCellIndex => Cells.Count - 1;
    }
}
