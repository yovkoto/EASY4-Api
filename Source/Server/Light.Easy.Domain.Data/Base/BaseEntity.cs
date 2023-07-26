namespace Light.Easy.Domain.Data.Base
{
    using System;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;

    public class EntityShemas
    {
        public const string TypeSchema = "type";
    }

    public class BaseEntity<T> : IEntity
    {
        [JsonProperty("id")]

        // [Column(Order = 0)]
        public T Id { get; set; }

        public string GetKey() => this.Id == null ? null : this.Id.ToString();
    }

    public class EntityCreated
    {
        public DateTime Created { get; set; } = DateTime.Now;
    }

    public class EntityCreatedChanged : EntityCreated, IEntityChanged
    {
        [HistoryCompare(Exclude = true)]
        public DateTime? Changed { get; set; } = DateTime.Now;
    }

    public class BaseEntityName<T> : BaseEntity<T>
    {
        public string Name { get; set; }

        public ListBase<T> ToListBase()
        {
            return new ListBase<T>()
            {
                Id = this.Id,
                Name = this.Name
            };
        }
    }

    public class BaseEntityNameChanged<T> : BaseEntityName<T>, IEntityChanged
    {
        [HistoryCompare(Exclude = true)]
        public DateTime? Changed { get; set; }

        public string ChangedBy { get; set; }
    }

    public class BaseEntityChanged<T> : BaseEntity<T>, IEntityChanged
    {
        [HistoryCompare(Exclude = true)]
        public DateTime? Changed { get; set; } = DateTime.Now;
    }

    public class BaseEntityCreated<T> : BaseEntity<T>
    {
        public DateTime Created { get; set; } = DateTime.Now;
    }

    public class BaseEntityCreatedChanged<T> : BaseEntityChanged<T>
    {
        public DateTime Created { get; set; } = DateTime.Now;
    }

    public class BaseEntityNameKey<T> : BaseEntityName<T>, IKeyable<string>
    {
        public string Key { get; set; }
    }

    public class BaseEntityNameKeyActive<T> : BaseEntityNameKey<T>, IActivatable
    {
        public EEntityActiveStatus ActiveStatus { get; set; }
    }

    public class BaseEntityChanged
    {
        [HistoryCompare(Exclude = true)]
        public DateTime? Changed { get; set; } = DateTime.Now;
    }

    public enum EEntityActiveStatus
    {
        Active = 1,
        Disabled = 0
    }

    public class BaseEntityPerson<T> : BaseEntity<T>, IHasPerson
    {
        public int SalutationId { get; set; }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public DateTime? Birthday { get; set; }
    }

    public class BaseEntityPersonAddress<T> : BaseEntityAddress<T>, IHasPerson
    {
        public int SalutationId { get; set; }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public DateTime? Birthday { get; set; }
    }

    public class BaseEntityAddress<T> : BaseEntity<T>, IHasAddress
    {
        public string Zip { get; set; }

        public string City { get; set; }

        public string Street { get; set; }

        public string Nr { get; set; }

        public string Nre { get; set; }
    }

    public class BaseEntityAddressChangedCreated<T> : BaseEntityAddress<T>, IHasAddress
    {
        [HistoryCompare(Exclude = true)]
        public DateTime? Changed { get; set; } = DateTime.Now;

        public DateTime Created { get; set; }
    }

    public class BaseEntityAddressChangedByCreated<T> : BaseEntityAddressChangedCreated<T>
    {
        public string ChangedBy { get; set; }
    }
}
