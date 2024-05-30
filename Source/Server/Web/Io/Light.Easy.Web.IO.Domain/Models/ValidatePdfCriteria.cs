namespace Light.Easy.Web.IO.Domain.Models
{
    using System.Collections.Generic;

    public class ValidatePdfCriteria
    {
        public ICollection<Criteria> Criteria = new List<Criteria>();
    }

    public abstract class Criteria
    {
        public string BrandKey { get; set; }
        public List<string> SearchCriteria { get; set; }
    }
}
