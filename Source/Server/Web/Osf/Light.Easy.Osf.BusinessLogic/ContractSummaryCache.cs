//namespace Light.Easy.Osf.BusinessLogic
//{
//    using Light.Easy.ContractSummary.Domain;
//    using Light.Easy.Domain.Abstractions;
//    using Light.Easy.Domain.Security;
//    using Light.Easy.Models.DTO.Booking;
//    using Light.Easy.Osf.BusinessLogic.Models;
//    using System;

//    public class ContractSummaryCache : ICacheable
//    {
//        public ContractSummaryCache()
//        {

//        }

//        public ContractSummaryCache(string contractSummaryId)
//        {
//            this.ContractSummaryId = contractSummaryId;
//        }

//        // Ex: osf:dealer:cs#50857158:AuftragsId
//        public string Key { get { return $"osf:dealer:cs#:{this.ContractSummaryId}"; } }

//        public OperationContextTyped<CsProcess> Context { get; set; }

//        public Guid ProcessId { get; set; }

//        public string VoId { get; set; }

//        public string ContractSummaryId { get; set; }

//        public string ArchivedContractSummaryId { get; set; }

//        public ContractSummaryRequestModel RequestToLig { get; set; }

//        public string ResponseFromLig { get; set; }

//        public string ResponseFromLigCallback { get; set; }

//        public string FileName { get; set; }

//        public DateTime Created { get; set; }

//        public DateTime? CallbackDate { get; set; }

//        public DateTime? ArhivedDate { get; set; }
//    }
//}
