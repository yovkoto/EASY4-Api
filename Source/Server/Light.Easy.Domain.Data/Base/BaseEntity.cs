namespace Light.Easy.Domain.Data.Base
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Attributes;
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;

    public class EntityShemas
    {
        public const string TypeSchema = "type";
    }

    public class BaseEntity<T> : IDirty, IEntity
    {
        [JsonProperty("id")]
        public T Id { get; set; }

        [NotMapped]
        [JsonIgnore]
        public EDirty Dirty { get; set; }

        public bool IsNew
        {
            get
            {
                var key = this.GetKey();

                if (key != null && key.IndexOf(Defaults.DefaultKeySeparator) > 0)
                {
                    // unable to determine so false
                    return false;
                }
                else if (typeof(int) == typeof(T))
                {
                    return this.Id.ToString() == "0";
                }
                else if (typeof(Guid) == typeof(T))
                {
                    return this.Id.ToString() == Guid.Empty.ToString();
                }

                return false;
            }
        }

        public object GetId() => this.Id;

        public virtual string GetKey() => this.Id == null ? null : this.Id.ToString();
    }

    public class EntityCreated
    {
        public DateTime Created { get; set; } = DateTime.Now;
    }

    public class EntityCreatedChanged : EntityCreated
    {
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

    public class BaseEntityNameChanged<T> : BaseEntityName<T>
    {
        public DateTime Changed { get; set; }

        public string ChangedBy { get; set; }
    }

    public class BaseEntityChanged<T> : BaseEntity<T>
    {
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

        /// <summary>
        /// used for cable
        /// </summary>
        public string AddressId { get; set; }

        public DateTime? Birthday { get; set; }
    }

    public class BaseEntityAddress<T> : BaseEntity<T>, IHasAddress
    {
        public string Zip { get; set; }

        public string City { get; set; }

        public string Street { get; set; }

        public string Nr { get; set; }

        public string Nre { get; set; }

        public Address GetAddress()
        {
            return new Address()
            {
                Zip = this.Zip,
                City = this.City,
                Street = this.Street,
                Nr = this.Nr,
                Nre = this.Nre
            };
        }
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
