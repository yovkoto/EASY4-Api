namespace Light.Easy.Fibre.BusinessLogic
{
    using Light.Easy.Fibre.BusinessLogic.Abstractions;
    using Light.Easy.Fibre.Domain.Classes;
    using Light.Easy.Fibre.Domain.DTO.Responses;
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

        public void HandleLogic(PreProcessedExcelFile sourceExcel)
        {
            throw new NotImplementedException();
        }

        public void HandleParsingDefinition(PreProcessedExcelFile sourceExcel)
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
