namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using NPOI.SS.UserModel;
    using NPOI.XSSF.UserModel;
    using System.Runtime.CompilerServices;

    public class ExcelWorkBookPreProcessor
    {
        private const string CommentIndicator = "#";

        private readonly DataFormatter dataFormatter;
        private XSSFFormulaEvaluator? formulaEvaluator;

        public ExcelWorkBookPreProcessor()
        {
            dataFormatter = new DataFormatter();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private PreProcessedExcelCell PreProcessCell(IRow row, int cellIndex)
        {
            var cell = row.GetCell(cellIndex, MissingCellPolicy.CREATE_NULL_AS_BLANK);

            var rawTextValue = dataFormatter.FormatCellValue(cell, formulaEvaluator);
            var textValue = CommonRoutines.Normalize(rawTextValue);

            var result = new PreProcessedExcelCell()
            {
                RawCell = cell!,
                TextValue = textValue
            };

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool ShouldProcessRow(IRow row, out PreProcessedExcelCell? normalizedFirstCell)
        {
            if (row != null)
            {
                normalizedFirstCell = PreProcessCell(row, 0);

                var normalizedFirstCellText = normalizedFirstCell.TextValue;

                return !(
                            string.IsNullOrWhiteSpace(normalizedFirstCellText)
                            || normalizedFirstCellText.StartsWith(CommentIndicator)
                         );
            }

            normalizedFirstCell = null;
            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private PreProcessedExcelRow? PreProcessRow(IRow row)
        {
            var processRow = ShouldProcessRow(row, out var processedFirstCell);

            if (processRow)
            {
                var cells = new List<PreProcessedExcelCell>() { processedFirstCell! };

                var cellCount = row.LastCellNum;

                for (var i = 1; i < cellCount; i++)
                {
                    var processedCell = PreProcessCell(row, i);

                    cells.Add(processedCell);
                }

                var result = new PreProcessedExcelRow
                {
                    RowNumber = row.RowNum,
                    Cells = cells
                };

                return result;
            }

            return null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private PreProcessedExcelSheet PreProcessSheet(ISheet sheet, XSSFFormulaEvaluator formulaEvaluator)
        {
            var rows = new List<PreProcessedExcelRow>();
            var rowCount = sheet.LastRowNum + 1; //Otherwise, will skip the last row.

            for (var i = 0; i < rowCount; i++)
            {
                var row = sheet.GetRow(i);

                if (row != null)
                {
                    var rowData = PreProcessRow(row);

                    if (rowData != null)
                    {
                        rows.Add(rowData);
                    }
                }
            }

            var result = new PreProcessedExcelSheet()
            {
                Name = sheet.SheetName,
                Rows = rows
            };

            return result;
        }

        public PreProcessedExcelWorkBook PreProcess(Stream stream, string name)
        {
            stream.Position = 0;

            var workbook = new XSSFWorkbook(stream);
            formulaEvaluator = new XSSFFormulaEvaluator(workbook);

            var sheetsCount = workbook.Count;
            var preProcessedSheets = new PreProcessedExcelSheet[sheetsCount];

            for (var i = 0; i < sheetsCount; i++)
            {
                var sheet = workbook.GetSheetAt(i);

                var preProcessedSheet = PreProcessSheet(sheet, formulaEvaluator);
                preProcessedSheets[i] = preProcessedSheet;
            }

            var result = new PreProcessedExcelWorkBook()
            {
                Name = name,
                PreProcessedSheets = preProcessedSheets
            };

            return result;
        }
    }
}
