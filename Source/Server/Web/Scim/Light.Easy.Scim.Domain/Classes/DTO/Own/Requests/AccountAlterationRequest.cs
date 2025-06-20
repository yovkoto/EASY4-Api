namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Requests
{
    using Light.Easy.Scim.Domain.Enumerations;
    using Newtonsoft.Json;

    public class AccountAlterationRequest
    {
        [JsonProperty("op")]
        public AlterationTypes AlterationType { get; set; }

        [JsonProperty("path")]
        public string PropertyName { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }
}
