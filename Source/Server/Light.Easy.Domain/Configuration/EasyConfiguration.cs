using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Configuration
{
    public class EasyConfiguration
    {
        public string AppKey { get; set; }
        public string Gateway { get; set; }
        public IEnumerable<Container> Containers { get; set; }
    }
}
