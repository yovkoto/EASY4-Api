using Light.Easy.Shared.Models;
using System;
using System.Collections.Generic;

namespace Light.Easy.Models.DTO.Store
{
    public class ProductDTO : IdName
    {
        public List<HardwareDTO> hardware { get; set; }

        public ProductDTO(string id, string name) : base(id, name) {
            this.hardware = new List<HardwareDTO>();
        }
    }
}
