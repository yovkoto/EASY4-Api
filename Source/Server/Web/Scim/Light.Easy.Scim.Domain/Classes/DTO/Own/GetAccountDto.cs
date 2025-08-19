namespace Light.Easy.Scim.Domain.Classes.DTO.Own
{
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    public class GetAccountDto : UpdateAccountRequest
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        public object WRAPPEDTEST { get; set; }

        public List<string> Groups { get; set; }
    }
}
