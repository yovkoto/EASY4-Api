namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class ConfigDTO
    {
        public ProductFamilyDTO family { get; set; }
        public ProductUIDTO ui { get; set; }
    }

    public class ProductFamilyDTO
    {
        public int sort { get; set; }
        public string name { get; set; }
    }

    public class ProductUIDTO
    {
        public string blister { get; set; }
        public string tooltip { get; set; }
    }
}
