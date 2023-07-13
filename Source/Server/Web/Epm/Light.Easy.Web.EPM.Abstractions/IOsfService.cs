namespace Light.Easy.Web.EPM.Abstractions
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;

    public interface IOsfService : IReadWriteService<OsfPropertyMap>
    {
        IEnumerable<OsfPropertyMap> GetPropertyMaps();

        IEnumerable<ProductHardwareOption> GetOptionMaps();
    }
}
