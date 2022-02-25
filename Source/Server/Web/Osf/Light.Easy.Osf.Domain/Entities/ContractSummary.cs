namespace Light.Easy.Osf.Domain.Entities
{
    using Light.Easy.Domain.Security;
    using System;

    public class ContractSummary
    {
        public string VoId { get; set; }

        public string ProcessId { get; set; }

        public string ContractSummaryId { get; set; }

        public string ArchivedContractSummaryId { get; set; }

        public string FileName { get; set; }

        public DateTime Created { get; set; }

        public DateTime? CallbackDate { get; set; }

        public DateTime? ArhivedDate { get; set; }

        public string Request { get; set; }

        public string Response { get; set; }

        public string Callback { get; set; }

        public string Context { get; set; }
    }
}
