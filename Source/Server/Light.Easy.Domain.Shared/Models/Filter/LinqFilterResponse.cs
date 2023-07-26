namespace Light.Easy.Domain.Shared.Models.Filter
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Models;

    public class LinqFilterResponse : ContainsErrorBase
    {
        public IList<ILinqFilterResponseModel> Data { get; set; }

        public Pagination Paging { get; set; }
    }
}
