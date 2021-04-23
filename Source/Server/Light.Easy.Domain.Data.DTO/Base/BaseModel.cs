namespace Light.Easy.Domain.Data.DTO.Base
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using Newtonsoft.Json;
    using System;
    using System.ComponentModel.DataAnnotations;

    public abstract class BaseModel
    {
        public EasyException error { get; protected set; }
    }

    public class BaseModelBooking<TKey> : BaseModelContext<TKey>
    {
        public TooltipDTO tooltip { get; set; }

        public FeeDTO activationFee { get; set; }

        public FeeDTO monthlyFee { get; set; }

        public ConfigDTO config { get; set; }
    }

    public class BaseModelContext<TKey> : BaseModel<TKey> { 
        public object context { get; set; }
    }

    public abstract class BaseModel<TKey> : BaseModel, IAuditInfo
    {
        [Key]
        [JsonProperty("id")]
        public TKey id { get; set; }

        [JsonProperty("name")]
        public string name { get; set; }

        [JsonIgnore]
        public string creator { get; set; }

        [JsonIgnore]
        public DateTime created { get; set; }

        [JsonIgnore]
        public DateTime? changed { get; set; }

        public ERequestState state { get; set; }

        /// <summary>
        /// Will add an Error object to current object, if supported
        /// </summary>
        /// <param name="error">The <see cref="EasyException"/> to be added </param>
        /// <exception cref="System.ArgumentException">Thrown whrn object does not implement IContainsError</exception>
        public void AppendError(EasyException error)
        {
            if (this is IContainsError)
            {
                this.error = error;
                //((IContainsError)this).AppendError(error);
            }
            else
            {
                throw new ArgumentException("Object should implement " + typeof(IContainsError).ToString());
            }
        }
    }
}

