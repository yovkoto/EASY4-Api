namespace Light.Easy.Gateway.Api.sys.defcon.Models
{
    using System;
    using System.Collections.Generic;

    public class DefConBrand
    {
        public string Id { get; set; }
        public bool Available { get; set; }
        public List<string> Categories { get; set; }
    }
}
