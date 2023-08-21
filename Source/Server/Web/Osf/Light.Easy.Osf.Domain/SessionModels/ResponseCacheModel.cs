namespace Light.Easy.Osf.Domain.SessionModels
{
    using Newtonsoft.Json;

    public class ResponseCacheModel
    {
        [JsonProperty("expires_in")]
        public int Expires { get; set; }

        [JsonProperty("access_token")]
        public string Token { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        public override string ToString()
        {
            return $"{this.TokenType} {this.Token}";
        }
    }
}
