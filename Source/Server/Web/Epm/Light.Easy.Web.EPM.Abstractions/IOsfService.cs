namespace Light.Easy.Web.EPM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using System.Collections.Generic;

    public interface IOsfService : IReadWriteService<OsfPropertyMap, int>
    {
        IEnumerable<OsfPropertyMap> GetPropertyMaps();
    }
}
