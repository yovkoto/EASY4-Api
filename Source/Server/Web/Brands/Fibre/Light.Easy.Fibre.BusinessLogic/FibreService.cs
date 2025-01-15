namespace Light.Easy.Fibre.BusinessLogic
{
    using Light.Easy.Fibre.BusinessLogic.Abstractions;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System.Runtime.CompilerServices;

    public class FibreService : IFibreService
    {
        private AvailabilityResponse availabilityResponse;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Initialize()
        {
            //StaticResourcesShim.ReadRulesFromStaticJson
        }


        public void InitializeOnce()
        {
            if (availabilityResponse == null)
            {
                Initialize();
            }
        }

        public void HandleLogic(PreProcessedExcelWorkBook sourceExcel)
        {
            throw new NotImplementedException();
        }

        public void HandleParsingDefinition(PreProcessedExcelWorkBook sourceExcel)
        {
            throw new NotImplementedException();
        }

        public AvailabilityResponse GetCombinationsResponse()
        {
            InitializeOnce();

            return availabilityResponse;
        }
    }
}
