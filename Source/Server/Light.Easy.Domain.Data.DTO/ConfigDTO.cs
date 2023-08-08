namespace Light.Easy.Domain.Data.DTO
{
    // public class ConfigDTO
    // {
    //    public ProductFamilyDTO Family { get; set; }
    //    public ProductUIDTO UI { get; set; }
    // }
    public class ProductFamilyDTO
    {
        public int Id { get; set; }

        public int Sort { get; set; }

        public string Name { get; set; }
    }

    public class ProductCategoryDTO
    {
        public int Id { get; set; }

        public int Sort { get; set; }

        public string Name { get; set; }
    }

    public class ProductUIDTO
    {
        public string Blister { get; set; }

        public string Tooltip { get; set; }
    }
}
