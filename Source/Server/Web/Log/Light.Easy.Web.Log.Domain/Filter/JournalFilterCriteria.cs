namespace Light.Easy.Web.Log.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class JournalFilterCriteria : FilterCriteriaPagination
    {
        public string Text { get; set; }
        public int Type { get; set; }
        public string Code { get; set; }
        public string Container { get; set; }
    }
}
