namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common
{
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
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
        private PreProcessedExcelCell PreProcessCell(PreProcessedExcelRow row, int cellIndex)
        {
            var sourceRow = row.SourceRow;
            var sourceCell = sourceRow.GetCell(cellIndex, MissingCellPolicy.CREATE_NULL_AS_BLANK);

            var rawTextValue = dataFormatter.FormatCellValue(sourceCell, formulaEvaluator);
            var textValue = CommonRoutines.Normalize(rawTextValue);

            var result = new PreProcessedExcelCell()
            {
                SourceCell = sourceCell!,
                TextValue = textValue
            };

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool ShouldProcessRow(PreProcessedExcelRow row, out PreProcessedExcelCell? normalizedFirstCell)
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
        private PreProcessedExcelRow? PreProcessRow(PreProcessedExcelSheet workSheet, IRow row)
        {
            var result = new PreProcessedExcelRow
            {
                SourceRow = row,
                WorkSheet = workSheet,
                RowNumber = row.RowNum
            };

            var processRow = ShouldProcessRow(result, out var processedTitleCell);

            if (processRow)
            {
                var cells = new List<PreProcessedExcelCell>() { processedTitleCell! };

                var cellCount = row.LastCellNum;

                for (var i = 1; i < cellCount; i++)
                {
                    var processedCell = PreProcessCell(result, i);
                    cells.Add(processedCell);
                }

                result.Cells = cells;

                return result;
            }

            return null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private PreProcessedExcelSheet PreProcessSheet(ISheet sheet, XSSFFormulaEvaluator formulaEvaluator)
        {
            var result = new PreProcessedExcelSheet();

            var rows = new List<PreProcessedExcelRow>();
            var rowCount = sheet.LastRowNum + 1; //Otherwise, will skip the last row.

            for (var i = 0; i < rowCount; i++)
            {
                var row = sheet.GetRow(i);

                if (row != null)
                {
                    var rowData = PreProcessRow(result, row);

                    if (rowData != null)
                    {
                        rows.Add(rowData);
                    }
                }
            }

            result.Name = sheet.SheetName;
            result.Rows = rows;

            return result;
        }

        public PreProcessedExcelWorkBook PreProcess(Stream stream)
        {
            XSSFWorkbook workbook = null;

            try
            {
                stream.Position = 0;
                workbook = new XSSFWorkbook(stream);
                formulaEvaluator = new XSSFFormulaEvaluator(workbook);
            }
            catch (Exception)
            {
                throw new GeneralExcelProcessingException("Not a valid Excel file.");
            }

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
                PreProcessedSheets = preProcessedSheets
            };

            return result;
        }
    }
}
