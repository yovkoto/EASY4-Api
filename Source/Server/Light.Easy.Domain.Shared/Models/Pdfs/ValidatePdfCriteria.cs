namespace Light.Easy.Domain.Shared.Models.Pdfs
{
    using System.Collections.Generic;

    public class ValidatePdfCriteria
    {
        public List<Criteria> Criteria { get; set; }
    }

    public class Criteria
    {
        public string BrandKey { get; set; }
        public List<string> SearchCriteria { get; set; }
    }
}
