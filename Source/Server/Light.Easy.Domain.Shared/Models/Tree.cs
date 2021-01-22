using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Shared.Models
{
    public class Tree : IdName
    {
        public List<Tree> children { get; set; }
    }
}
