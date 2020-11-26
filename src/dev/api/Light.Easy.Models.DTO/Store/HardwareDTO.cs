using Light.Easy.Shared.Enums;
using Light.Easy.Shared.Models;
using System;
using System.Collections.Generic;

namespace Light.Easy.Models.DTO.Store
{
    public class HardwareDTO : IdName
    {
        public EBusinessCase businessCase { get; set; }

        public EActivationType activationType { get; set; }

        public List<OptionDTO> options { get; set; }

        public HardwareDTO(string id, string name) : base(id, name)
        {
            this.options = new List<OptionDTO>();
        }
    }
}
