namespace Light.Easy.Domain.Shared.GlobalConfigSettings
{
    using System.Collections.Generic;

    public class ValidatePdfCriteriaSettings
    {
        public List<BrandCriteria> Criteria { get; set; }
    }

    public class BrandCriteria
    {
        public string BrandKey { get; set; }

        public List<string> SearchCriteria { get; set; }
    }
}
