namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Osf.BusinessLogic.Models;
    using System.Xml;

    public class ContractSummaryCache : ICacheable
    {
        public const string HashKey = "ContractSummaryCache";
        // Ex: osf:dealer:cs#50857158:AuftragsId
        public string Key { get { return $"{ContainerContext.Current.Configuration.AppKey}:dealer:cs#{this.VoId}:{this.ContractId}"; } }

        public OperationContext Context { get; set; }
        public string ContractId { get; set; }
        public string VoId { get; set; }

        public ContractSummaryCache(string contractId, string voId, OperationContext context = null)
        {
            this.ContractId = contractId;
            this.VoId = voId;
            this.Context = context;
        }

        public ContractSummaryModel RequestToLig { get; set; }

        public XmlDocument ResponseFromLig { get; set; }

        public XmlDocument ResponseFromLigCallback { get; set; }
    }
}
