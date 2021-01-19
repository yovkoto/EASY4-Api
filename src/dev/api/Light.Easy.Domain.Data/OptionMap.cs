namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Enums;
    using Newtonsoft.Json;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("StoreOptionMap")]
    public class OptionMap : BaseEntity<int>
    {
        [JsonProperty("productHardwareId")]
        public int ProductHardwareId { get; set; }

        [JsonProperty("productHardware")]
        public virtual ProductHardware ProductHardware { get; set; }

        [JsonProperty("optionId")]
        public int OptionId { get; set; }

        [JsonProperty("option")]
        public virtual Option Option { get; set; }

        [JsonProperty("businessCaseId")]
        public int BusinessCaseId { get; set; }

        [JsonProperty("activationTypeId")]
        public int ActivationTypeId { get; set; }

        [JsonProperty("mandatory")]
        public bool? Mandatory { get; set; }

        [JsonProperty("available")]
        public bool? Available { get; set; }

        [NotMapped]
        public EBusinessCase BusinessCase
        {
            get
            {
                return (EBusinessCase)this.BusinessCaseId;
            }
            set
            {
                this.BusinessCaseId = (int)value;
            }
        }

        [NotMapped]
        public EActivationType ActivationType
        {
            get
            {
                return (EActivationType)this.ActivationTypeId;
            }
            set
            {
                this.ActivationTypeId = (int)value;
            }
        }
    }
}
