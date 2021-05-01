using Light.Easy.Domain.Data;
using Light.Easy.Web.EPM.DataAccess;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace Light.Easy.Web.EPM.BusinessLogic
{
    public class OsfService
    {
        private readonly EpmDbContext dbContext;

        public OsfService(EpmDbContext dbContext) {
            this.dbContext = dbContext;
        }

        public IEnumerable<OsfPropertyMap> GetPropertyMaps() {
            return this.dbContext.OsfPropertyMaps.ToList();
        }
    }
}
