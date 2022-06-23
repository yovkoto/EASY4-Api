namespace Light.Easy.Web.EPM.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OptionGroupEPM
    {
        public string Brand { get; set; }
        public string OptionId { get; set; }
        public string ProductId { get; set; }
        public string HardwareId { get; set; }
        public int? BusinessCase { get; set; }
        public int? ActivationType { get; set; }
        public int? TypeId { get; set; }
        public List<string> Options { get; set; }
    }
}
