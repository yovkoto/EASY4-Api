namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;
    using System.Collections.Generic;

    public class BrandDTO : BaseModelContext<string>, IMapFrom<Brand>, IContainsError, IBusObject, ICacheable
    {
        public List<ProductDTO> products { get; set; } = new List<ProductDTO>();

        public List<ProductDTO> bookableProducts { get; set; } = new List<ProductDTO>();

        /// <summary>
        /// all possible hardware for the brand
        /// </summary>
        public List<HardwareDTO> hardware { get; set; }

        public List<OptionDTO> options { get; set; }

        public string Key
        {
            get
            {
                return $"{this.id}:portfolio";
            }
        }
    }
}
