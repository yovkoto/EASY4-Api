namespace Light.Easy.Web.IO.Domain.Models
{
    using System.Collections.Generic;

    public class ValidatePdfCriteria
    {
        public List<Criterion> Criteria { get; set; }
    }

    public class Criterion
    {
        public string BrandKey { get; set; }
        public List<string> SearchCriteria { get; set; }
    }
}
