namespace Light.Easy.Domain.Data.Base
{
    using Newtonsoft.Json;

    public class BaseEntity<T>
    {
        [JsonProperty("id")]
        public T Id { get; set; }
    }

    public class BaseEntityIdIntName : BaseEntity<int>
    {
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class BaseEntityIdIntNameKey : BaseEntityIdIntName
    {
        [JsonProperty("key")]
        public string Key { get; set; }
    }
}
