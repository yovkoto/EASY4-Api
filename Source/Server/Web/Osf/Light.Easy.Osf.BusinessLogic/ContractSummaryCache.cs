namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Osf.BusinessLogic.Models;
    using Light.Easy.Osf.Domain.ContractSummaryModels;
    using System.Xml;

    public class ContractSummaryCache : ICacheable
    {
        public const string HashKey = "ContractSummaryCache";
        // Ex: osf:dealer:cs#50857158:AuftragsId
        public string Key { get { return $"{ContainerContext.Current.Configuration.AppKey}:dealer:cs#:{this.ContractId}"; } }

        public OperationContext Context { get; set; }
        public string ContractId { get; set; }
        public string VoId { get; set; }

        public ContractSummaryCache(string contractId, OperationContext context = null)
        {
            this.ContractId = contractId;
            this.Context = context;
        }

        public ContractSummaryRequestModel RequestToLig { get; set; }

        public string ResponseFromLig { get; set; }

        public string ResponseFromLigCallback { get; set; }
    }
}
