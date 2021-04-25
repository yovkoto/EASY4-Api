namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class ConfigDTO
    {
        public ProductFamilyDTO Family { get; set; }
        public ProductUIDTO UI { get; set; }
    }

    public class ProductFamilyDTO
    {
        public int Sort { get; set; }
        public string Name { get; set; }
    }

    public class ProductUIDTO
    {
        public string Blister { get; set; }
        public string Tooltip { get; set; }
    }
}
