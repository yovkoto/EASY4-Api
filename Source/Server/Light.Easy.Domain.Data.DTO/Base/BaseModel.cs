namespace Light.Easy.Domain.Data.DTO.Base
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using MongoDB.Bson.Serialization.Attributes;
    using Newtonsoft.Json;

    public abstract class BaseModel
    {
        [NotMapped]
        public EasyException Error { get; protected set; }
    }

    public class BaseModelBooking<TKey> : BaseModelContext<TKey>
    {
        public TooltipDTO Tooltip { get; set; }

        public FeeDTO ActivationFee { get; set; }

        public FeeDTO MonthlyFee { get; set; }

        // public ConfigDTO Config { get; set; }
    }

    public class BaseModelContext<TKey> : BaseModel<TKey>
    {
        [NotMapped]
        public object Context { get; set; }
    }

    public class BaseModelSessionContext<TKey> : BaseModelContext<TKey>
    {
        [NotMapped]
        public Guid? SessionId { get; set; }
    }

    public abstract class BaseModel<TKey> : BaseModel, IAuditInfo, IEntity, IHasCreator, IHasId
    {
        [Key]
        public TKey Id { get; set; }

        public string Name { get; set; }

        // 2023-09-30 sm => no more ignroed.
        public string Creator { get; set; }

        // 2021-10-13 sm removed for bookService.contract
        [JsonIgnore]
        public virtual DateTime Created { get; set; } = DateTime.Now;

        [JsonIgnore]
        public DateTime? Changed { get; set; }

        public ERequestState? State { get; set; }

        /// <summary>
        /// Will add an Error object to current object, if supported
        /// </summary>
        /// <param name="error">The <see cref="EasyException"/> to be added </param>
        /// <exception cref="System.ArgumentException">Thrown whrn object does not implement IContainsError</exception>
        public void AppendError(EasyException error)
        {
            if (this is IContainsError)
            {
                this.Error = error;

                // ((IContainsError)this).AppendError(error);
            }
            else
            {
                throw new ArgumentException("Object should implement " + typeof(IContainsError).ToString());
            }
        }

        public string GetKey() => this.Id == null ? null : this.Id.ToString();

        public object GetId() => this.GetKey();
    }
}
