namespace Light.Easy.Domain.Shared.Models
{
    using Newtonsoft.Json;

    public class IdName
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        public IdName() { }

        public IdName(string id, string name)
         => (this.Id, this.Name) = (id, name);
    }
}
