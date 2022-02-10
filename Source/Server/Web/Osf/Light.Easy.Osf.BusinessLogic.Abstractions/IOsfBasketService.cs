using Light.Easy.ContractSummary.Domain;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    public interface IOsfBasketService
    {
        Task<IEnumerable<KeyValuePair<Guid, ProductDTO>>> Prepare(OperationContext context);
    }
}
