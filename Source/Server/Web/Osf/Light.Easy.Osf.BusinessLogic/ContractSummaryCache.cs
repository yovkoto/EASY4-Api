namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Models;
    using System;

    public class ContractSummaryCache : ICacheable
    {
        public const int CacheExpirationMinutes = 60 * 48; // two days

        public ContractSummaryCache(string contractSummaryId, OperationContextTyped<ProcessDTO> context = null)
        {
            this.ContractSummaryId = contractSummaryId;
            this.Context = context;
        }

        // Ex: osf:dealer:cs#50857158:AuftragsId
        public string Key { get { return $"{ContainerContext.Current.Configuration.AppKey}:dealer:cs#:{this.ContractSummaryId}"; } }

        public OperationContextTyped<ProcessDTO> Context { get; set; }

        public Guid ProcessId { get; set; }

        public string VoId { get; set; }

        public string ContractSummaryId { get; set; }

        public string ArchivedContractSummaryId { get; set; }

        public ContractSummaryRequestModel RequestToLig { get; set; }

        public string ResponseFromLig { get; set; }

        public string ResponseFromLigCallback { get; set; }

        public string FileName { get; set; }
    }
}
