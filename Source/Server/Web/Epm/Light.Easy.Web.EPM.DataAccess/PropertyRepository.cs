namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.EPM.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class PropertyRepository : EntityFrameworkReadWriteRepository<PropertyType, DbContext>, IPropertyRepository
    {
        private readonly DbContext dbContext;

        public PropertyRepository(EpmDbContext epmDbContext) : base() => dbContext = epmDbContext;



        protected override DbContext GetDbContext() => this.dbContext;
    }
}
