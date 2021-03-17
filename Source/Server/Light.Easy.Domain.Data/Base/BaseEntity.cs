namespace Light.Easy.Domain.Data.Base
{
    using Light.Easy.Domain.Common.Interfaces;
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
        public DateTime? changed { get; set; } = DateTime.Now;
    }

    public class BaseEntityCreated<T> : BaseEntity<T>
    {
        public DateTime created { get; set; } = DateTime.Now;
    }

    public class BaseEntityCreatedChanged<T> : BaseEntityChanged<T>
    {
        public DateTime created { get; set; } = DateTime.Now;
    }

    public class BaseEntityNameKey<T> : BaseEntityName<T>
    {
        public string key { get; set; }
    }

    public class BaseEntityPerson<T> : BaseEntity<T>, IHasPerson
    {
        public int salutationId { get; set; }

        public string firstname { get; set; }

        public string surname { get; set; }

        public DateTime? birthday { get; set; }
    }

    public class BaseEntityPersonAddress<T> : BaseEntityAddress<T>, IHasPerson
    {
        public int salutationId { get; set; }

        public string firstname { get; set; }

        public string surname { get; set; }

        public DateTime? birthday { get; set; }
    }

    public class BaseEntityAddress<T> : BaseEntity<T>, IHasAddress
    { 
        public string zip { get; set; }

        public string city { get; set; }

        public string street { get; set; }

        public string nr { get; set; }

        public string nre { get; set; }
    }
}
