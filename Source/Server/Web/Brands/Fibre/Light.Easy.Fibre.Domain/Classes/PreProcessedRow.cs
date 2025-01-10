namespace Light.Easy.Fibre.Domain.Classes
{
    public class PreProcessedRow
    {
        public List<PreProcessedExcelCell> Cells { get; set; }

        public int LastCellIndex => Cells.Count - 1;
    }
}
