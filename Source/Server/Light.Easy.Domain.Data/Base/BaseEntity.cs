namespace Light.Easy.Domain.Data.Base
{
    using Newtonsoft.Json;
    using System;

    public class BaseEntity<T>
    {
        [JsonProperty("id")]
        public T id { get; set; }
    }

    public class BaseEntityName<T> : BaseEntity<T>
    {
        public string name { get; set; }
    }

    public class BaseEntityNameChanged<T> : BaseEntityName<T>
    {
        public DateTime changed { get; set; }

        public string changedBy { get; set; }
    }

    public class BaseEntityChanged<T> : BaseEntity<T>
    {
        public DateTime changed { get; set; }

        public string changedBy { get; set; }
    }

    public class BaseEntityNameKey<T> : BaseEntityName<T>
    {
        public string key { get; set; }
    }

    public class BaseEntityAddress<T> : BaseEntity<T>
    { 
        public string zip { get; set; }

        public string city { get; set; }

        public string street { get; set; }

        public string nr { get; set; }

        public string nre { get; set; }
    }
}
