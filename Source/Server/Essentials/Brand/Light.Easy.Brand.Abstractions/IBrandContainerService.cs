using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Brand.Abstractions
{
    public interface IBrandContainerService
    {
        BrandDTO GetPortfolio(EasyPrincipal principal);


    }
}
