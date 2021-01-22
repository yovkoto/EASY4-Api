using Light.Easy.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Shared.Models
{
    public class Tel
    {
        public string prefix { get; set; }

        public string number { get; set; }

        public ETelType type { get; set; }
    }
}
