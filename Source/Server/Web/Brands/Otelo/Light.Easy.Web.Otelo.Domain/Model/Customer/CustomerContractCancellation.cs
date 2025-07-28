namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;
    using System;

    public class CustomerContractDismissalCancellation : BaseModelContext<object>, IContainsError
    {
        [JsonProperty("contract_dismissal")]
        public bool ContractDismissal { get; set; }

        [JsonProperty("possible_dismissal")]
        public PossibleDismissal PossibleDismissal { get; set; }

        [JsonProperty("pending_dismissal")]
        public PendingDismissal PendingDismissal { get; set; }
    }

    public class PossibleDismissal
    {
        [JsonProperty("possible_dismissal_reasons")]
        public PossibleDismissalReason[] PossibleDismissalReasons { get; set; }

        [JsonProperty("next_possible_dismissal_date")]
        public DateOnly NextPossibleDismissalDate { get; set; }
    }

    public class PossibleDismissalReason
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("reason_key")]
        public string ReasonKey { get; set; }
    }

    public class PendingDismissal
    {
        [JsonProperty("dismissal_date")]
        public DateOnly DismissalDate { get; set; }
    }
}