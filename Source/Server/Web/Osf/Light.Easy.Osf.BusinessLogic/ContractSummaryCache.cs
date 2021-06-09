using Light.Easy.Domain.Abstractions;
using Light.Easy.Domain.Common.Context;
using Light.Easy.Domain.Security;

namespace Light.Easy.Osf.BusinessLogic
{
    public class ContractSummaryCache : ICacheable
    {
        public OperationContext Context { get; set; }

        public string ContractId { get; set; }

        public ContractSummaryCache(string contractId, OperationContext context = null)
        {
            this.ContractId = contractId;
            this.Context = context;
        }

        public string Key { get { return $"{ContainerContext.Current.Configuration.AppKey}:summary#{this.ContractId}"; } }
    }
}
