namespace Light.Easy.Fibre.BusinessLogic
{
    using Light.Easy.Fibre.BusinessLogic.Abstractions;
    using Light.Easy.Fibre.BusinessLogic.Availability;
    using Light.Easy.Fibre.Domain.Enumerations;
    using System.Collections.Generic;

    public class FibreService : IFibreService
    {
        public void ProcessWorkBookUpload(WorkBookTypes workBookType, byte[] bytes, out List<string> warnings)
        {
            AvailabilityStaticResourcesShim.SwapWorkbook(workBookType, bytes, out warnings);
        }
    }
}
