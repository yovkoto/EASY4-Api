namespace Light.Easy.Web.EPM.BusinessLogic
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.EPM.DataAccess;
    using System.Collections.Generic;
    using System.Linq;

    public class OsfService
    {
        private readonly EpmDbContext dbContext;

        public OsfService(EpmDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IEnumerable<OsfPropertyMap> GetPropertyMaps()
        {
            return this.dbContext.OsfPropertyMaps.ToList();
        }
    }
}
