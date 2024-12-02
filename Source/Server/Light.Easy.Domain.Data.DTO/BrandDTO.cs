namespace Light.Easy.Domain.Data.DTO
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;
    using Newtonsoft.Json;

    public class OptionMapDTO
    {
        public string ProductId { get; set; }

        public string HardwareId { get; set; }

        public string OptionId { get; set; }

        public bool Mandatory { get; set; }

        public EBusinessCase BusinessCase { get; set; }

        public EActivationType ActivationType { get; set; }

        public EServiceType ServiceType { get; set; }

        public EConfigTypeProductSubService ConfigType { get; set; }
    }

    public class BrandDTO : BaseModelContext<string>, IMapFrom<Brand>, IContainsError, IBusObject, ICacheable
    {
        public List<ProductDTO> Products { get; set; } = new List<ProductDTO>();

        public List<ProductDTO> BookableProducts { get; set; } = new List<ProductDTO>();

        /// <summary>
        /// all possible hardware for the brand
        /// </summary>
        public List<HardwareDTO> Hardware { get; set; }

        public List<OptionDTO> Options { get; set; }

        public List<OptionMapDTO> Maps { get; set; }

        public bool Filtered { get; set; }

        public string KeyBrand { get; set; }

        // public List<OptionActionDTO> OptionActions { get; set; }

        // public List<OptionRuleDTO> OptionRules { get; set; }
        [JsonIgnore]
        public string Key => $"{this.Id}:portfolio";
    }
}
