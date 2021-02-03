using Light.Easy.Domain.Data.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Store.Web
{
    public interface IStoreWebService
    {
        BrandDTO GetBrandPortfolio(string brand);
    }
}
