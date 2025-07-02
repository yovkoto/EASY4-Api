namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IOsfBasketService
    {
        Task<IEnumerable<KeyValuePair<Guid, ProductDTO>>> Prepare(OperationContext context);

        IHasOsfKey SearchCustomer(string needle);

        object SearchInventory(string needle, bool actual);
    }
}
