using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Security;

namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    public interface IOsfBasketService
    {
        Task<IEnumerable<KeyValuePair<Guid, ProductDTO>>> Prepare(OperationContext context);

        IHasOsfKey SearchCustomer(string needle);

        object SearchInventory(string needle, bool actual);
    }
}
