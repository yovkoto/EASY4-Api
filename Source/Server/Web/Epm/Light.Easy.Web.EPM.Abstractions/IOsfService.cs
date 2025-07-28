namespace Light.Easy.Web.EPM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using System.Collections.Generic;

    public interface IOsfService : IReadWriteService<OsfPropertyMap>
    {
        IEnumerable<OsfPropertyMap> GetPropertyMaps();

        IEnumerable<ProductHardwareOption> GetOptionMaps();
    }
}
