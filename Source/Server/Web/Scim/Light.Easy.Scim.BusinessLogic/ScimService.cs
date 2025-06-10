namespace Light.Easy.Scim.BusinessLogic
{
    using Light.Easy.Scim.BusinessLogic.Abstractions;
    using Light.Easy.Scim.Domain.Enumerations;
    using System.Collections.Generic;

    public class ScimService : IScimService
    {
        public void ProcessWorkBookUpload(WorkBookTypes workBookType, byte[] bytes, out List<string> warnings)
        {
            StaticResourcesShim.SwapWorkbook(workBookType, bytes, out warnings);
        }
    }
}
