namespace Light.Easy.Domain.Shared.Models.Base
{
    using Newtonsoft.Json;

    public class BaseModel<T>
    {
        [JsonProperty("id")]
        public T Id { get; set; }

        public string Name { get; set; }
    }
}
