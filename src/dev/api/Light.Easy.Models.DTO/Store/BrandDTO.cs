using Light.Easy.Shared.Models;
using System;
using System.Collections.Generic;

namespace Light.Easy.Models.DTO.Store
{
    public class BrandDTO : IdName
    {
        public List<ProductDTO> products { get; set; }

        public BrandDTO(string id, string name) : base(id, name)
        {
            this.products = new List<ProductDTO>();
        }
    }
}
