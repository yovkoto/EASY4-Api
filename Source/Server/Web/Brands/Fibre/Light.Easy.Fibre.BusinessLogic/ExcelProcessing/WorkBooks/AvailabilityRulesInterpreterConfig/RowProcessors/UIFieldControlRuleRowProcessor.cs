namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.RowProcessors
{
    using Amazon.Runtime.Internal.Transform;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.CellProcessors;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System.Collections.Generic;

    internal class UIFieldControlRuleRowProcessor : ExcelRowProcessor<UIFieldControlRule>
    {
        private const int DaysRestrictionCellIndex = CommonRoutines.RowTitleCellIndex + 1;
        private const int FieldConnectionCellIndex = DaysRestrictionCellIndex + 1;
        private const int VisibilityModifiersCellIndex = FieldConnectionCellIndex; //Note: It's the same cell as the FieldConnection.

        private DaysRestrictionProcessor daysRestrictionProcessor = new DaysRestrictionProcessor();
        private FieldConnectionProcessor fieldConnectionProcessor = new FieldConnectionProcessor();
        private VisibilityModifiersProcessor visibilityModifiersProcessor = new VisibilityModifiersProcessor();

        protected override Dictionary<int, IExcelCellProcessor[]> CellIndicesToCellProcessors { get; }

        public UIFieldControlRuleRowProcessor(PreProcessedExcelSheet workSheet, PreProcessedExcelRow row, string titleCell)
            : base(workSheet, row, titleCell)
        {
            CellIndicesToCellProcessors = new Dictionary<int, IExcelCellProcessor[]>()
            {
                { DaysRestrictionCellIndex, new []{ daysRestrictionProcessor } },
                { FieldConnectionCellIndex, new IExcelCellProcessor[]{fieldConnectionProcessor, visibilityModifiersProcessor } }
            };
        }

        protected override UIFieldControlRule Extract()
        {
            var daysRestriction = daysRestrictionProcessor.Result;
            var visibilityType = daysRestrictionProcessor.VisibilityType;

            var result = new UIFieldControlRule()
            {
                DaysRestriction = daysRestriction,
                VisibilityType = visibilityType
            };

            var fieldConnection = fieldConnectionProcessor.Result;

            if (fieldConnection != null)
            {
                //TODO: Days restriction de-duplication.                    
                fieldConnection.DaysRestriction = daysRestriction;

                result.FieldConnection = fieldConnection;
            }

            var visibilityModifiers = visibilityModifiersProcessor.Result;

            // TODO: Refactor once FieldConnection/VisibilityModifiers are reconciled into a coherent structure.
            if (
                    !string.IsNullOrWhiteSpace(visibilityModifiersProcessor.CellText) 
                    && fieldConnection == null 
                    && visibilityModifiers == null
                )
            {
                visibilityModifiersProcessor.ThrowCellProcessingException($"Could not convert value to a rule.");
            }

            result.VisibilityModifiers = visibilityModifiers;

            return result;
        }
    }
}
