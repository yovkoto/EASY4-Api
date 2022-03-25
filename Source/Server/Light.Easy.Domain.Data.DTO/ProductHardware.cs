namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class ProductHardwareOption
    {
        public string Brand { get; set; }
        public string ProductKey { get; set; }
        public string HardwareKey { get; set; }
        public string OptionKey { get; set; }

        public string ProductOsfKey { get; set; }
        public string HardwareOsfKey { get; set; }
        public string OptionOsfKey { get; set; }
    }
}
