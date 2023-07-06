namespace Light.Easy.Web.EPM.Abstractions
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System.Collections.Generic;

    public interface IPropertyRepository : IReadWriteRepository<PropertyType>
    {
    }
}
