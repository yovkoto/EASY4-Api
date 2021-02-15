using Light.Easy.Domain.Data.DTO;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace Light.Easy.Store.DataAccess.Abstractions
{
    public interface IPortfolioService
    {
        BrandDTO Prepare(IPrincipal principal);

        /// <summary>
        /// Will apply some logic to the default EPM setings of a brand
        /// </summary>
        /// <param name="portfolio"></param>
        BrandDTO Apply(BrandDTO portfolio);
    }
}
