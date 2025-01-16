namespace Light.Easy.Fibre.BusinessLogic
{
    using Light.Easy.Fibre.BusinessLogic.Abstractions;
    using Light.Easy.Fibre.BusinessLogic.Availability;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using Light.Easy.Fibre.Domain.Enumerations;

    public class FibreService : IFibreService
    {       
        public void ProcessWorkBookUpload(WorkBookTypes workBookType, byte[] bytes)
        {
            AvailabilityStaticResourcesShim.SwapWorkbook(workBookType, bytes);
        }
    }
}
