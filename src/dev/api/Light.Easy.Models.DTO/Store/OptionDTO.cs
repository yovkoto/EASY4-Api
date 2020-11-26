using Light.Easy.Shared.Enums;
using Light.Easy.Shared.Models;
using System;
using System.Collections.Generic;

namespace Light.Easy.Models.DTO.Store
{
    public class OptionDTO : IdName
    {
        public EServiceType type { get; set; }

        public IEnumerable<string> excludes { get; set; }

        public IEnumerable<OptionDTO> children { get; set; }

        public bool mandatory { get; set; }

        public bool available { get; set; }

        public OptionDTO(string id, string name) : base(id, name)
        {
            this.children = new List<OptionDTO>();
        }
    }
}
