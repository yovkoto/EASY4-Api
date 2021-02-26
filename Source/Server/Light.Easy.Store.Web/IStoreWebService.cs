using Light.Easy.Domain.Data.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Store.Web
{
    /// <summary>
    /// Interface for all store-web requests
    /// </summary>
    public interface IStoreWebService
    {
        BrandDTO GetBrandPortfolio(string brand);
    }
}
