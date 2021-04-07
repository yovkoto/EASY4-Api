namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using System;

    using Newtonsoft.Json;

    public class CustomerContractDismissalCancellation
    {
        [JsonProperty("contract_dismissal")]
        public bool contractDismissal { get; set; }

        [JsonProperty("possible_dismissal")]
        public PossibleDismissal possibleDismissal { get; set; }

        [JsonProperty("pending_dismissal")]
        public object pendingDismissal { get; set; }
    }

    public class PossibleDismissal
    {
        [JsonProperty("possible_dismissal_reasons")]
        public PossibleDismissalReason[] possibleDismissalReasons { get; set; }

        [JsonProperty("next_possible_dismissal_date")]
        public DateTimeOffset nextPossibleDismissalDate { get; set; }
    }

    public class PossibleDismissalReason
    {
        [JsonProperty("description")]
        public string description { get; set; }

        [JsonProperty("reason_key")]
        public string reasonKey { get; set; }
    }


    
}