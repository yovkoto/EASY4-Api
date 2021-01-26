namespace Light.Easy.Domain.Data.DTO.Base
{
    using Newtonsoft.Json;
    using System;
    using System.ComponentModel.DataAnnotations;

    public abstract class BaseModel<TKey> : IAuditInfo
    {
        [Key]
        [JsonProperty("id")]
        public TKey Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        public DateTime CreatedOn { get; set; }

        public DateTime? ModifiedOn { get; set; }

    }
}
