namespace Light.Easy.Store.Domain
{
    using Newtonsoft.Json;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("StoreOptionExclude")]
    public class OptionExclude
    {
        [JsonProperty("optionId")]
        public int OptionId { get; set; }

        [JsonProperty("option")]
        public virtual Option Option { get; set; }

        [JsonProperty("excludeId")]
        public int ExcludeId { get; set; }

        [JsonProperty("exclude")]
        public virtual Option Exclude { get; set; }
    }
}
