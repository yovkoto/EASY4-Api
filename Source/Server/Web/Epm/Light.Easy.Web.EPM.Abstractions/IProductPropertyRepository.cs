namespace Light.Easy.Web.EPM.Abstractions
{
    using Light.Easy.Core.Cache.DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IProductPropertyRepository : IReadWriteRepository<ProductProperty>
    {
    }
}
