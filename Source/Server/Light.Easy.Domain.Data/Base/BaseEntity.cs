namespace Light.Easy.Domain.Data.Base
{
    using Newtonsoft.Json;

    public class BaseEntity<T>
    {
        [JsonProperty("id")]
        public T id { get; set; }
    }

    public class BaseEntityIdIntName : BaseEntity<int>
    {
        public string name { get; set; }
    }

    public class BaseEntityIdIntNameKey : BaseEntityIdIntName
    {
        public string key { get; set; }
    }
}
