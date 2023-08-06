namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public enum EEmailConfirmationStatus
    {
        CREATED,
        REMINDED,
        VALIDATED,
        NOT_VALIDATED,
        NO_PROCESS_FOUND
    }

    public class EmailConfirmation : BaseModelContext<string> , IContainsError
    {
        [JsonProperty("email_validation_status")]
        [JsonConverter(typeof(StringEnumConverter))]
        public EEmailConfirmationStatus Statuss { get; set; }

        public string Email { get; set; }

        public string Token { get; set; }

        [JsonProperty("client_customer_id")]
        public string CustomerId { get; set; }

        public string Birthdate { get; set; }

        [JsonProperty("solicitor_id")]
        public string SolicitorId { get; set; }
    }
}
