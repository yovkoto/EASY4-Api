namespace Light.Easy.Fibre.BusinessLogic.Abstractions
{
    using Light.Easy.Fibre.Domain.Classes;
    using Light.Easy.Fibre.Domain.DTO.Responses;

    public interface IFibreService
    {
        void InitializeOnce();
        void HandleLogic(PreProcessedExcelFile sourceExcel);
        void HandleParsingDefinition(PreProcessedExcelFile sourceExcel);
        AvailabilityResponse GetCombinationsResponse();
    }
}
