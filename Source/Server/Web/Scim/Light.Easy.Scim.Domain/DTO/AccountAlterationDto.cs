namespace Light.Easy.Scim.Domain.DTO
{
    using Light.Easy.Scim.Domain.Enumerations;
    using Newtonsoft.Json;

    public class AccountAlterationDto
    {
        [JsonProperty("op")]
        public AlterationTypes AlterationType { get; set; }

        [JsonProperty("path")]
        public string PropertyName { get; set; }

        [JsonProperty("value")]
        public string NewValue { get; set; }
    }
}
