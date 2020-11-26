using System;

namespace Light.Easy.Core.Domain
{
    public class BaseEntity<T>
    {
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
