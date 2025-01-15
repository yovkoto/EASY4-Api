namespace Light.Easy.Fibre.BusinessLogic.Abstractions
{
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public interface IFibreService
    {
        void InitializeOnce();
        void HandleLogic(PreProcessedExcelWorkBook sourceExcel);
        void HandleParsingDefinition(PreProcessedExcelWorkBook sourceExcel);
        AvailabilityResponse GetCombinationsResponse();
    }
}
