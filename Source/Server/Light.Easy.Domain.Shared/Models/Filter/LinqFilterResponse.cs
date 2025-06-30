namespace Light.Easy.Domain.Shared.Models.Filter
{
    using Light.Easy.Domain.Common.Models;
    using System.Collections.Generic;

    public class LinqFilterResponse : ContainsErrorBase
    {
        public IList<ILinqFilterResponseModel> Data { get; set; }

        public Pagination Paging { get; set; }
    }
}
