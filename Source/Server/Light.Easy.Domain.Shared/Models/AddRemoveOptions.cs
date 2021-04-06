using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Shared.Models
{
    public class AddRemoveOptions
    {
        public IEnumerable<string> add { get; set; }

        public IEnumerable<string> remove { get; set; }
    }
}
